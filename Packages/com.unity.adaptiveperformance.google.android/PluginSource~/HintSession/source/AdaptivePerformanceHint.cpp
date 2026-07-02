// this define is required to silence linker error, alternate option is to link with static C++ library which increases binary size up to 200Kb
// ld.lld: error: undefined symbol: std::__ndk1::__libcpp_verbose_abort(char const*, ...)
// >>> referenced by stdexcept:243 (D:/Work/android-ndk-r27c/build/../toolchains/llvm/prebuilt/windows-x86_64/sysroot/usr/include/c++/v1/stdexcept:243)
// >>>               ./obj/local/armeabi-v7a/objs/AdaptivePerformanceHint/__/source/AdaptivePerformanceHint.o:(std::__ndk1::__throw_length_error[abi:nn180000](char const*))
// >>> referenced by new:176 (D:/Work/android-ndk-r27c/build/../toolchains/llvm/prebuilt/windows-x86_64/sysroot/usr/include/c++/v1/new:176)
// >>>               ./obj/local/armeabi-v7a/objs/AdaptivePerformanceHint/__/source/AdaptivePerformanceHint.o:(std::__throw_bad_array_new_length[abi:nn180000]())
#define _LIBCPP_VERBOSE_ABORT(...) __builtin_abort()

#include <pthread.h>
#include <inttypes.h>
#include <android/performance_hint.h>
#include <android/log.h>
#include "AdaptivePerformanceHint.h"

#define LOG(...) ((void)__android_log_print( ANDROID_LOG_DEBUG, "Unity", __VA_ARGS__ ))

std::vector<std::unique_ptr<HintSession> > hintSessions;

static double lastAbsoluteCpuTime = -1.0;
static pthread_mutex_t mutex = PTHREAD_MUTEX_INITIALIZER;
static int64_t gfx_pid = -1;
static bool multi_threaded = false;
static bool debug_logging = false;

class HintSessionReport
{
public:
    HintSessionReport(APerformanceHintManager* hint_manager, const std::vector<pid_t>& threads, int64_t target_duration)
    {
        static_assert(sizeof(pid_t) == sizeof(int32_t),
            "thread id types incompatible");
        hint_session_ = APerformanceHint_createSession(hint_manager, threads.data(), threads.size(), target_duration);

        if (hint_session_)
            LOG("[AP ADPF] APerformanceHintSession %p is created for %d threads with target duration %d ms", hint_session_, (int)threads.size(), (int)(target_duration / 1000000));
        else
            LOG("[AP ADPF] APerformanceHintSession is not created");
    }

    virtual ~HintSessionReport()
    {
        if (hint_session_)
            APerformanceHint_closeSession(hint_session_);
    }

    bool Created() const
    {
        return hint_session_;
    }

    void UpdateTargetWorkDuration(int64_t target_duration) const
    {
        if (hint_session_)
        {
            int result = APerformanceHint_updateTargetWorkDuration(hint_session_, target_duration);
            if (debug_logging)
                LOG("[AP ADPF] APerformanceHintSession %p target duration %d ms", hint_session_, (int)(target_duration / 1000000));
        }
    }

    virtual void ReportCpuCompletionTime(int64_t total_duration, int64_t cpu_duration, int64_t gpu_duration, int64_t work_start) const
    {
        if (hint_session_)
        {
            int result = APerformanceHint_reportActualWorkDuration(hint_session_, total_duration);
            if (debug_logging)
                LOG("[AP ADPF] APerformanceHintSession %p total %d ms", hint_session_, (int)(total_duration / 1000000));
        }
    }

    static HintSessionReport* CreateHintSessionReport(APerformanceHintManager* hint_manager, const std::vector<pid_t>& threads, int64_t target_duration);

protected:
    APerformanceHintSession* hint_session_ = nullptr;
};

class WorkDurationHintSessionReport : public HintSessionReport
{
public:
    WorkDurationHintSessionReport(APerformanceHintManager* hint_manager, const std::vector<pid_t>& threads, int64_t target_duration)
        : HintSessionReport(hint_manager, threads, target_duration)
    {
        if (__builtin_available(android 35, *))
            work_duration_ = AWorkDuration_create();
    }

    ~WorkDurationHintSessionReport() override
    {
        if (!work_duration_)
            return;
        if (__builtin_available(android 35, *))
            AWorkDuration_release(work_duration_);
    }

    void ReportCpuCompletionTime(int64_t total_duration, int64_t cpu_duration, int64_t gpu_duration, int64_t work_start) const override
    {
        if (work_duration_ && hint_session_)
        {
            if (__builtin_available(android 35, *))
            {
                AWorkDuration_setWorkPeriodStartTimestampNanos(work_duration_, work_start);
                AWorkDuration_setActualGpuDurationNanos(work_duration_, gpu_duration);
                AWorkDuration_setActualCpuDurationNanos(work_duration_, cpu_duration);
                AWorkDuration_setActualTotalDurationNanos(work_duration_, total_duration);
                int result = APerformanceHint_reportActualWorkDuration2(hint_session_, work_duration_);
                if (debug_logging)
                    LOG("[AP ADPF] APerformanceHintSession %p total %d ms cpu %d ms gpu %d ms start %d ms", hint_session_, (int)(total_duration / 1000000), (int)(cpu_duration / 1000000), (int)(gpu_duration / 1000000), (int)(work_start / 1000000));
                return;
            }
        }
        // fallback
        HintSessionReport::ReportCpuCompletionTime(total_duration, cpu_duration, gpu_duration, work_start);
    }

private:
    AWorkDuration* work_duration_ = nullptr;
};

class AdpfHintSession : public HintSession
{
public:
    AdpfHintSession(const std::vector<pid_t>& threads, int64_t target_duration)
    {
        hint_manager_ = APerformanceHint_getManager();
        if (!hint_manager_)
        {
            LOG("[AP ADPF] APerformanceHintManager is null");
            return;
        }
        hint_session_report_ = HintSessionReport::CreateHintSessionReport(hint_manager_, threads, target_duration);
    }

    ~AdpfHintSession() override
    {
        if (hint_session_report_)
            delete hint_session_report_;
    }

    bool Created() const override
    {
        return hint_manager_ && hint_session_report_ && hint_session_report_->Created();
    }

    void ReportCpuCompletionTimes(int64_t total_duration, int64_t cpu_duration, int64_t gpu_duration, int64_t work_start) const override
    {
        if (hint_session_report_)
            hint_session_report_->ReportCpuCompletionTime(total_duration, cpu_duration, gpu_duration, work_start);
    }

    void UpdateTargetWorkDuration(int64_t target_duration) const override
    {
        if (hint_session_report_)
            hint_session_report_->UpdateTargetWorkDuration(target_duration);
    }

private:
    APerformanceHintManager* hint_manager_ = nullptr;
    HintSessionReport* hint_session_report_ = nullptr;
};

// static
HintSessionReport* HintSessionReport::CreateHintSessionReport(
    APerformanceHintManager* hint_manager,
    const std::vector<pid_t>& threads,
    int64_t target_duration)
{
    if (__builtin_available(android 35, *))
        return new WorkDurationHintSessionReport(hint_manager, threads, target_duration);
    else
        return new HintSessionReport(hint_manager, threads, target_duration);
}

std::unique_ptr<HintSession> HintSession::CreateAdpf(const std::vector<pid_t>& threads, int64_t target_duration)
{
    return std::make_unique<AdpfHintSession>(threads, target_duration);
}

EXPORT(bool) Unity_AdaptivePerformance_Hint_Multithreaded()
{
    return multi_threaded;
}

EXPORT(void) Unity_AdaptivePerformance_Hint_EnableLog(bool enable)
{
    debug_logging = enable;
}

EXPORT(int) Unity_AdaptivePerformance_Hint_CreateSession(bool mainThread, bool gfxThread, int64_t target_duration)
{
    if (!mainThread && !gfxThread)
    {
        LOG("[AP ADPF] Trying to create APerformanceHintSession without threads.");
        return -1;
    }
    std::vector<pid_t> tids;
    const pid_t main_thread_id = gettid();
    if (mainThread)
    {
        tids.push_back(main_thread_id);
    }
    if (gfxThread)
    {
        pthread_mutex_lock(&mutex);
        const pid_t gfx_thread_id = gfx_pid;
        pthread_mutex_unlock(&mutex);
        if (main_thread_id != gfx_thread_id) // adding gfx thread id to the list time makes sense for Multithreaded Rendering only
        {
            tids.push_back(gfx_thread_id);
            multi_threaded = true;
        }
    }
    if (tids.size() == 0)
    {
        LOG("[AP ADPF] Trying to create separate APerformanceHintSession for gfx thread whithout using Multithreaded Rendering.");
        return -1;
    }
    std::unique_ptr<HintSession> hintSession = HintSession::CreateAdpf(tids, target_duration);
    if (!hintSession->Created())
    {
        delete hintSession.release();
        return -1;
    }
    hintSessions.push_back(std::move(hintSession));
    return hintSessions.size() - 1;
}

EXPORT(void) Unity_AdaptivePerformance_Hint_Teardown()
{
    hintSessions.clear();
}

EXPORT(void) Unity_AdaptivePerformance_Hint_ReportCompletionTimes(int session, int64_t total_duration, int64_t cpu_duration, int64_t gpu_duration, int64_t work_start)
{
    if (session >= 0 && session < hintSessions.size())
        hintSessions[session]->ReportCpuCompletionTimes(total_duration, cpu_duration, gpu_duration, work_start);
}

EXPORT(void) Unity_AdaptivePerformance_Hint_UpdateTargetWorkDuration(int session, int64_t target_duration)
{
    if (session >= 0 && session < hintSessions.size())
        hintSessions[session]->UpdateTargetWorkDuration(target_duration);
}

static void Unity_AdaptivePerformance_Hint_PluginCallback(int eventId, void* data)
{
    pthread_mutex_lock(&mutex);
    gfx_pid =  gettid();
    pthread_mutex_unlock(&mutex);
}

EXPORT(void*) Unity_AdaptivePerformance_Hint_GetPluginCallback()
{
    return (void*)&Unity_AdaptivePerformance_Hint_PluginCallback;
}

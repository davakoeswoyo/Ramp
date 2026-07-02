#pragma once

#include <vector>

#define EXPORT(RETURN_TYPE) extern "C" RETURN_TYPE __attribute__ ((visibility ("default")))

EXPORT(bool) Unity_AdaptivePerformance_Hint_Multithreaded();
EXPORT(void) Unity_AdaptivePerformance_Hint_EnableLog(bool enable);
EXPORT(int) Unity_AdaptivePerformance_Hint_CreateSession(bool mainThread, bool gfxThread, int64_t target_duration);
EXPORT(void) Unity_AdaptivePerformance_Hint_Teardown();
EXPORT(void) Unity_AdaptivePerformance_Hint_ReportCompletionTimes(int session, int64_t thread1_duration, int64_t thread2_duration, int64_t gpu_duration, int64_t work_start);
EXPORT(void) Unity_AdaptivePerformance_Hint_UpdateTargetWorkDuration(int session, int64_t target_duration);
EXPORT(void*) Unity_AdaptivePerformance_Hint_GetPluginCallback();

class HintSession
{
public:
    static std::unique_ptr<HintSession> CreateAdpf(const std::vector<pid_t>& thread_id, int64_t target_duration);

    virtual ~HintSession() = default;

    virtual bool Created() const = 0;

    virtual void ReportCpuCompletionTimes(int64_t total_duration, int64_t cpu_duration, int64_t gpu_duration, int64_t work_start) const = 0;

    virtual void UpdateTargetWorkDuration(int64_t target_duration) const = 0;
};

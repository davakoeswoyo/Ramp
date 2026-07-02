#include <android/thermal.h>
#include "AdaptivePerformanceThermalHeadroom.h"
#include <limits>

static AThermalManager *thermalManager;

static int latestThermalStatus = -1;

static int Unity_AdaptivePerformance_ThermalHeadroom_ConvertStatus(AThermalStatus status)
{
    int thermalStatus = (int)status;
    switch (status)
    {
        case ATHERMAL_STATUS_CRITICAL: //platform has done everything to reduce power.
        case ATHERMAL_STATUS_EMERGENCY: //Key components in platform are shutting down due to thermal condition. Device functionalities will be limited.
        case ATHERMAL_STATUS_SEVERE: //Severe throttling where UX is largely impacted.
        case ATHERMAL_STATUS_SHUTDOWN: //Need shutdown immediately.
        case ATHERMAL_STATUS_MODERATE: //Moderate throttling where UX is not largely impacted.
            thermalStatus = 2;
            break;
        case ATHERMAL_STATUS_LIGHT: //Light throttling where UX is not impacted.
            thermalStatus = 1;
            break;
        case ATHERMAL_STATUS_NONE: //Not under throttling.
            thermalStatus = 0;
            break;
        case ATHERMAL_STATUS_ERROR: //Error in thermal status.
        default:
            thermalStatus = -1;
            break;
    }

    return thermalStatus;
}

// Function pointer to the C# function
// The syntax is like this: ReturnType (*VariableName)(ParamType ParamName, ...)
void(*onHighTempWarning)(int warningLevel);

static void Unity_AdaptivePerformance_ThermalHeadroom_PluginCallback(void *data, AThermalStatus status)
{
    latestThermalStatus = Unity_AdaptivePerformance_ThermalHeadroom_ConvertStatus(status);
    onHighTempWarning(latestThermalStatus);
}

EXPORT(void) Unity_AdaptivePerformance_ThermalHeadroom_Setup(void(*_onHighTempWarning)(int))
{
    thermalManager = AThermal_acquireManager();
    onHighTempWarning = _onHighTempWarning;
    AThermal_registerThermalStatusListener(thermalManager, &Unity_AdaptivePerformance_ThermalHeadroom_PluginCallback, (void*)NULL);
}

EXPORT(void) Unity_AdaptivePerformance_ThermalHeadroom_Teardown()
{
    AThermal_unregisterThermalStatusListener(thermalManager, &Unity_AdaptivePerformance_ThermalHeadroom_PluginCallback, (void*)NULL);
    AThermal_releaseManager(thermalManager);
}

EXPORT(int) Unity_AdaptivePerformance_ThermalHeadroom_GetLatestThermalStatus()
{
    AThermalStatus status = AThermal_getCurrentThermalStatus(thermalManager);
    latestThermalStatus = Unity_AdaptivePerformance_ThermalHeadroom_ConvertStatus(status);
    return latestThermalStatus;
}

EXPORT(void*) Unity_AdaptivePerformance_ThermalHeadroom_GetPluginCallback()
{
    return (void*)&Unity_AdaptivePerformance_ThermalHeadroom_PluginCallback;
}

EXPORT(double) Unity_AdaptivePerformance_ThermalHeadroom_GetThermalHeadroomForSeconds(int forecastSeconds)
{
    if (__builtin_available(android 31, *))
    {
        return AThermal_getThermalHeadroom(thermalManager, forecastSeconds);
    }
    return std::numeric_limits<double>::quiet_NaN();
}

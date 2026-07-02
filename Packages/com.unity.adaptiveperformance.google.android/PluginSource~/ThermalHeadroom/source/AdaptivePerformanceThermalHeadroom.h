#pragma once

#define EXPORT(RETURN_TYPE) extern "C" RETURN_TYPE __attribute__ ((visibility ("default")))

EXPORT(void) Unity_AdaptivePerformance_ThermalHeadroom_Setup(void(*_onHighTempWarning)(int));
EXPORT(void) Unity_AdaptivePerformance_ThermalHeadroom_Teardown();
EXPORT(int) Unity_AdaptivePerformance_ThermalHeadroom_GetLatestThermalStatus();
EXPORT(void*) Unity_AdaptivePerformance_ThermalHeadroom_GetPluginCallback();
EXPORT(double) Unity_AdaptivePerformance_ThermalHeadroom_GetThermalHeadroomForSeconds(int forecastSeconds);

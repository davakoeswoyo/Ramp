LOCAL_PATH := $(call my-dir)
SRC_DIR := ../source

include $(CLEAR_VARS)
LOCAL_MODULE := AdaptivePerformanceThermalHeadroom
LOCAL_C_INCLUDES += $(SRC_DIR)
LOCAL_LDLIBS := -llog -landroid
LOCAL_ARM_MODE := arm

LOCAL_SRC_FILES += $(SRC_DIR)/AdaptivePerformanceThermalHeadroom.cpp

# build
include $(BUILD_SHARED_LIBRARY)

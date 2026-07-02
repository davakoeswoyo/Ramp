#!/bin/bash
echo ""
echo "AdaptivePerformanceThermalHeadroom.cpp..."
$ANDROID_NDK_ROOT/ndk-build.cmd NDK_PROJECT_PATH=. NDK_APPLICATION_MK=./jni/Application.mk $*
mv libs/arm64-v8a/libAdaptivePerformanceThermalHeadroom.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/arm64-v8a/libAdaptivePerformanceThermalHeadroom.so
mv libs/armeabi-v7a/libAdaptivePerformanceThermalHeadroom.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/armeabi-v7a/libAdaptivePerformanceThermalHeadroom.so
mv libs/x86/libAdaptivePerformanceThermalHeadroom.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/x86/libAdaptivePerformanceThermalHeadroom.so
mv libs/x86_64/libAdaptivePerformanceThermalHeadroom.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/x86_64/libAdaptivePerformanceThermalHeadroom.so

echo ""
echo "Cleaning up / removing build folders..."  #optional..
#rm -rf libs
rm -rf obj

echo ""
echo "Done!"
read -p "Press any key to resume ..."

#!/bin/bash
echo ""
echo "Compiling AdaptivePerformanceHint.cpp..."
$ANDROID_NDK_ROOT/ndk-build.cmd NDK_PROJECT_PATH=. NDK_APPLICATION_MK=./jni/Application.mk $*
mv libs/arm64-v8a/libAdaptivePerformanceHint.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/arm64-v8a/libAdaptivePerformanceHint.so
mv libs/armeabi-v7a/libAdaptivePerformanceHint.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/armeabi-v7a/libAdaptivePerformanceHint.so
mv libs/x86/libAdaptivePerformanceHint.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/x86/libAdaptivePerformanceHint.so
mv libs/x86_64/libAdaptivePerformanceHint.so ../../Runtime/Plugins/Android/AdaptivePerformanceAndroid/x86_64/libAdaptivePerformanceHint.so

echo ""
echo "Cleaning up / removing build folders..."  #optional..
#rm -rf libs
rm -rf obj

echo ""
echo "Done!"
read -p "Press any key to resume ..."

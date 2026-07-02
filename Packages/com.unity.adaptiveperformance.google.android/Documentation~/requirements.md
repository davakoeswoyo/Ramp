---
uid: ap-android-requirements
---

# Requirements

This page lists the minimum requirements you need to use the Adaptive Performance Android provider.

## Unity Editor compatibility

Adaptive Performance Android is a [core Unity package](https://docs.unity3d.com/Manual/pack-core.html). This means its version is tied to the Unity Editor version, and the Editor automatically provides the correct version of the package.

## Device support

Adaptive Performance Android currently supports devices that run Android 12+.

The following features currently only run on Google Pixel 6+ models and require Android 13.

* [GameManager](https://developer.android.com/reference/android/app/GameManager) APIs
  * [getGameMode](https://developer.android.com/reference/android/app/GameManager#getGameMode())
  * [setGameState](https://developer.android.com/reference/android/app/GameManager#setGameState(android.app.GameState))
  
> [!NOTE]
> This section lists general support from major manufacturers, but some devices might not report the correct values. 

## Android and Unity Version support

| **Android API**              | **Android** | Unity (LTS)<br/>**2021.3** | Unity (LTS)<br/>**2022.2** | Unity (Preview)<br/>**2023.1+**|
|:-----------------------------|:-----------:|:--------------------------:|:--------------------------:|:------------------------------:|
| ADPF - Thermal APIs          |   12 (S)    |           **Y**            |           **Y**            |             **Y**              |
| ADPF - Performance Hint APIs |   13 (T)    |           **Y**            |           **Y**            |             **Y**              |
| GameMode APIs                |   13 (T)    |             N              |             N              |             **Y**              |
| GameState APIs               |   13 (T)    |             N              |             N              |             **Y**              |

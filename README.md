Vibration Unity Package
===

## Description
Vibration and haptics for Android and iOS, based on [Benoît Freslon's Vibration](https://github.com/BenoitFreslon/Vibration) (MIT).

- `Vibration.Play(HapticType)`: `Light`, `Medium`, `Heavy`, `Selection`, `Success`, `Warning`, `Error`, or `Default` (the phone's normal buzz).
- Android 10 (API 29) and newer play the phone's own haptic effects; older phones play a short pattern. iOS uses Apple's impact, selection and notification feedback.
- The older calls still work: `VibratePop` (Medium), `VibratePeek` (Light), `VibrateNope` (Error), `Vibrate()`, `Vibrate(milliseconds)`, `Vibrate(pattern, repeat)`, `Cancel`, `HasVibrator`, `AndroidVersion`. `Init` is optional.
- `Vibration.state`: false turns every vibration off. Saving it is up to your project.
- `Vibration.minInterval`: seconds between two haptics. 0 (default) plays each at once; above 0, haptics wait in a queue so none is lost, each played at least `minInterval` after the frame of the previous one (unscaled time). `Cancel` and a change of the active scene clear the queue.
- `Vibration.Vibrated`: an event for every vibration played. `Vibration.logInEditor` logs them in the Editor console.
- In a web build opened inside Bale, with [noname-oneup-bale](https://github.com/sajadimn/noname-oneup-bale) in the project, every vibration plays as Bale's own haptic feedback (a custom pattern plays one medium impact). Other web pages don't vibrate. The package is optional.
- The Android build gets `android.permission.VIBRATE` automatically.

## Dependencies
- `com.unity.modules.androidjni` (built into Unity).

## How to use
1. Add this package.
2. Call `Vibration.Play(HapticType.Light);`. No prefab or scene object is needed.
3. To try every haptic on a phone, import the Example sample from the Package Manager.

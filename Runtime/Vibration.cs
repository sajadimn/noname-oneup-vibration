using System;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

public static class Vibration
{
#if UNITY_IOS
    [DllImport("__Internal")]
    private static extern bool _HasVibrator();

    [DllImport("__Internal")]
    private static extern void _VibrateHaptic(int type);
#endif

    private const int AndroidOneShotVersion = 26;
    private const int AndroidVibratorManagerVersion = 31;
    private const int AndroidDefaultAmplitude = -1;
    private const int NoRepeat = -1;

    public static bool state = true;
    public static float minInterval;
    public static bool logInEditor;

    public static event Action<HapticType> Vibrated;

    private static readonly VibrationSpacer Spacer = new VibrationSpacer();

    private static bool initialized;
    private static int androidVersion;
    private static VibrationRunner runner;

#if UNITY_ANDROID
    private static AndroidJavaObject vibrator;
    private static AndroidJavaClass vibrationEffect;
#endif

    public static int Pending => Spacer.Pending;

    public static int AndroidVersion
    {
        get
        {
            Init();
            return androidVersion;
        }
    }

    public static void Init()
    {
        if (initialized)
            return;

        initialized = true;
        if (Application.platform == RuntimePlatform.Android)
            InitAndroid();
    }

    public static void Play(HapticType type)
    {
        if (!state)
            return;

        if (minInterval <= 0f)
        {
            Emit(type);
            return;
        }

        Spacer.Request(type);
        EnsureRunner();
        Tick();
    }

    public static void Tick()
    {
        Tick(Time.unscaledTime);
    }

    public static void Tick(float now)
    {
        if (Spacer.TryNext(now, minInterval, out HapticType type))
            Emit(type);
    }

    public static void VibratePop()
    {
        Play(HapticType.Medium);
    }

    public static void VibratePeek()
    {
        Play(HapticType.Light);
    }

    public static void VibrateNope()
    {
        Play(HapticType.Error);
    }

    public static void Vibrate()
    {
        Play(HapticType.Default);
    }

    public static void Vibrate(long milliseconds)
    {
        Vibrate(new[] {0, milliseconds}, NoRepeat);
    }

    public static void Vibrate(long[] pattern, int repeat)
    {
        if (!state || pattern == null || pattern.Length == 0)
            return;

        Raise(HapticType.Custom);
        Init();
        if (Application.platform == RuntimePlatform.Android)
            VibrateAndroid(pattern, repeat);
        else if (Application.isMobilePlatform)
            VibrateDevice();
        else if (Application.platform == RuntimePlatform.WebGLPlayer)
            PlayBale(HapticType.Default);
    }

    public static void Cancel()
    {
        Spacer.Clear();
        Init();
#if UNITY_ANDROID
        vibrator?.Call("cancel");
#endif
    }

    public static bool HasVibrator()
    {
        Init();
#if UNITY_ANDROID
        if (Application.platform == RuntimePlatform.Android)
            return vibrator != null && vibrator.Call<bool>("hasVibrator");
#elif UNITY_IOS
        if (Application.platform == RuntimePlatform.IPhonePlayer)
            return _HasVibrator();
#elif UNITY_WEBGL && ONEUP_BALE
        return BaleManager.IsInBale;
#endif
        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void RegisterSceneChange()
    {
        Spacer.Clear();
        runner = null;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private static void OnActiveSceneChanged(Scene previous, Scene next)
    {
        Spacer.Clear();
    }

    private static void Emit(HapticType type)
    {
        if (!state)
            return;

        Raise(type);
        Init();
        if (Application.platform == RuntimePlatform.Android)
            PlayAndroid(type);
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
            PlayIos(type);
        else if (Application.platform == RuntimePlatform.WebGLPlayer)
            PlayBale(type);
    }

    private static void Raise(HapticType type)
    {
        if (logInEditor && Application.isEditor)
            Debug.Log($"Vibration - {type}");

        Vibrated?.Invoke(type);
    }

    private static void EnsureRunner()
    {
        if (runner != null || !Application.isPlaying)
            return;

        GameObject runnerObject = new GameObject(nameof(VibrationRunner)) {hideFlags = HideFlags.HideAndDontSave};
        UnityEngine.Object.DontDestroyOnLoad(runnerObject);
        runner = runnerObject.AddComponent<VibrationRunner>();
    }

    private static void VibrateDevice()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }

    private static void PlayIos(HapticType type)
    {
        int haptic = VibrationPlanner.GetIosHaptic(type);
        if (haptic < 0)
        {
            VibrateDevice();
            return;
        }
#if UNITY_IOS
        _VibrateHaptic(haptic);
#endif
    }

    private static void PlayBale(HapticType type)
    {
#if ONEUP_BALE
        if (!BaleManager.IsInBale)
            return;

        switch (type)
        {
            case HapticType.Light:
                BaleManager.Instance.Impact(BaleImpact.Light);
                break;
            case HapticType.Heavy:
                BaleManager.Instance.Impact(BaleImpact.Heavy);
                break;
            case HapticType.Selection:
                BaleManager.Instance.SelectionChanged();
                break;
            case HapticType.Success:
                BaleManager.Instance.Notice(BaleNotice.Success);
                break;
            case HapticType.Warning:
                BaleManager.Instance.Notice(BaleNotice.Warning);
                break;
            case HapticType.Error:
                BaleManager.Instance.Notice(BaleNotice.Error);
                break;
            default:
                BaleManager.Instance.Impact(BaleImpact.Medium);
                break;
        }
#endif
    }

    private static void InitAndroid()
    {
#if UNITY_ANDROID
        try
        {
            using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
                androidVersion = version.GetStatic<int>("SDK_INT");
        }
        catch (Exception)
        {
            androidVersion = VibrationPlanner.ParseAndroidVersion(SystemInfo.operatingSystem);
        }

        try
        {
            using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (androidVersion >= AndroidVibratorManagerVersion)
                {
                    using (AndroidJavaObject manager = activity.Call<AndroidJavaObject>("getSystemService", "vibrator_manager"))
                        vibrator = manager.Call<AndroidJavaObject>("getDefaultVibrator");
                }
                else
                {
                    vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
            }

            if (androidVersion >= AndroidOneShotVersion)
                vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect");
        }
        catch (Exception exception)
        {
            vibrator = null;
            Debug.LogWarning($"Vibration - Android vibrator not available: {exception.Message}");
        }
#endif
    }

    private static void PlayAndroid(HapticType type)
    {
#if UNITY_ANDROID
        if (vibrator == null)
            return;

        if (type == HapticType.Default)
        {
            VibrateDevice();
            return;
        }

        int effect = VibrationPlanner.GetAndroidEffect(type);
        if (effect != VibrationPlanner.NoAndroidEffect && androidVersion >= VibrationPlanner.AndroidEffectsVersion)
        {
            using (AndroidJavaObject predefined = vibrationEffect.CallStatic<AndroidJavaObject>("createPredefined", effect))
                vibrator.Call("vibrate", predefined);
            return;
        }

        VibrateAndroid(VibrationPlanner.GetAndroidPattern(type), NoRepeat);
#endif
    }

    private static void VibrateAndroid(long[] pattern, int repeat)
    {
#if UNITY_ANDROID
        if (vibrator == null)
            return;

        if (androidVersion < AndroidOneShotVersion)
        {
            vibrator.Call("vibrate", pattern, repeat);
            return;
        }

        if (pattern.Length == 2 && pattern[0] == 0 && repeat == NoRepeat)
        {
            using (AndroidJavaObject oneShot = vibrationEffect.CallStatic<AndroidJavaObject>("createOneShot", pattern[1], AndroidDefaultAmplitude))
                vibrator.Call("vibrate", oneShot);
            return;
        }

        using (AndroidJavaObject waveform = vibrationEffect.CallStatic<AndroidJavaObject>("createWaveform", pattern, repeat))
            vibrator.Call("vibrate", waveform);
#endif
    }
}

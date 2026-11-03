using System.Text.RegularExpressions;

public static class VibrationPlanner
{
    public const int NoAndroidEffect = -1;
    public const int AndroidEffectsVersion = 29;
    public const int AndroidEffectClick = 0;
    public const int AndroidEffectDoubleClick = 1;
    public const int AndroidEffectTick = 2;
    public const int AndroidEffectHeavyClick = 5;

    private static readonly Regex ApiPattern = new Regex(@"API-(\d+)");

    public static int ParseAndroidVersion(string operatingSystem)
    {
        if (string.IsNullOrEmpty(operatingSystem))
            return 0;

        Match match = ApiPattern.Match(operatingSystem);
        return match.Success ? int.Parse(match.Groups[1].Value) : 0;
    }

    public static int GetAndroidEffect(HapticType type)
    {
        switch (type)
        {
            case HapticType.Light:
            case HapticType.Selection:
                return AndroidEffectTick;
            case HapticType.Medium:
                return AndroidEffectClick;
            case HapticType.Heavy:
                return AndroidEffectHeavyClick;
            case HapticType.Success:
                return AndroidEffectDoubleClick;
            default:
                return NoAndroidEffect;
        }
    }

    public static long[] GetAndroidPattern(HapticType type)
    {
        switch (type)
        {
            case HapticType.Light:
                return new long[] {0, 15};
            case HapticType.Medium:
                return new long[] {0, 25};
            case HapticType.Heavy:
                return new long[] {0, 50};
            case HapticType.Selection:
                return new long[] {0, 10};
            case HapticType.Success:
                return new long[] {0, 25, 60, 25};
            case HapticType.Warning:
                return new long[] {0, 40, 80, 40};
            case HapticType.Error:
                return new long[] {0, 50, 50, 50, 50, 50};
            default:
                return new long[] {0, 400};
        }
    }

    public static int GetIosHaptic(HapticType type)
    {
        switch (type)
        {
            case HapticType.Light:
                return 0;
            case HapticType.Medium:
                return 1;
            case HapticType.Heavy:
                return 2;
            case HapticType.Selection:
                return 10;
            case HapticType.Success:
                return 20;
            case HapticType.Warning:
                return 21;
            case HapticType.Error:
                return 22;
            default:
                return -1;
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;

public class VibrationExample : MonoBehaviour
{
    public Text inputTime;
    public Text inputPattern;
    public Text inputRepeat;
    public Text txtAndroidVersion;

    private static readonly HapticType[] Haptics =
    {
        HapticType.Light, HapticType.Medium, HapticType.Heavy, HapticType.Selection,
        HapticType.Success, HapticType.Warning, HapticType.Error,
    };

    private void Start()
    {
        Vibration.logInEditor = true;
        txtAndroidVersion.text = "Android Version: " + Vibration.AndroidVersion + " / Has vibrator: " + Vibration.HasVibrator();
    }

    public void TapVibrate()
    {
        Vibration.Vibrate();
    }

    public void TapVibrateCustom()
    {
        Vibration.Vibrate(long.Parse(inputTime.text));
    }

    public void TapVibratePattern()
    {
        string[] patterns = inputPattern.text.Replace(" ", "").Split(',');
        long[] longs = Array.ConvertAll(patterns, long.Parse);
        Vibration.Vibrate(longs, int.Parse(inputRepeat.text));
    }

    public void TapCancelVibrate()
    {
        Vibration.Cancel();
    }

    public void TapPopVibrate()
    {
        Vibration.VibratePop();
    }

    public void TapPeekVibrate()
    {
        Vibration.VibratePeek();
    }

    public void TapNopeVibrate()
    {
        Vibration.VibrateNope();
    }

    private void OnGUI()
    {
        float scale = Screen.height / 1280f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float x = Screen.width / scale - 260f;
        for (int i = 0; i < Haptics.Length; i++)
        {
            if (GUI.Button(new Rect(x, 40f + i * 90f, 240f, 80f), Haptics[i].ToString()))
                Vibration.Play(Haptics[i]);
        }
    }
}

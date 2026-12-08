using System.Runtime.InteropServices;
using UnityEngine;

namespace Entropile.Platform
{
    /// <summary>
    /// Plays a haptic pattern: steps of (milliseconds, amplitude 0..1), amplitude 0 being a pause.
    /// Android: VibrationEffect waveforms with amplitudes. WebGL: navigator.vibrate (Android browsers;
    /// iOS Safari ignores it). iOS: until the small Core Haptics plugin (implementation concept 2.2) exists,
    /// only the strong cues reach the one vibration iOS gives Unity. Editor: nothing.
    /// </summary>
    public interface IHaptics
    {
        void Play((int ms, float amp)[] steps, bool strong);
    }

    public static class HapticsDevice
    {
        public static IHaptics Create()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidHaptics();
#elif UNITY_WEBGL && !UNITY_EDITOR
            return new WebHaptics();
#elif UNITY_IOS && !UNITY_EDITOR
            return new IosHaptics();
#else
            return new NoHaptics();
#endif
        }
    }

    public sealed class NoHaptics : IHaptics
    {
        public void Play((int ms, float amp)[] steps, bool strong) { }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    public sealed class AndroidHaptics : IHaptics
    {
        AndroidJavaObject _vibrator;
        bool _amplitudes;

        public AndroidHaptics()
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                _amplitudes = _vibrator != null && _vibrator.Call<bool>("hasAmplitudeControl");
            }
            catch (System.Exception e) { Debug.LogWarning("Entropile haptics: " + e.Message); _vibrator = null; }
        }

        public void Play((int ms, float amp)[] steps, bool strong)
        {
            if (_vibrator == null || steps.Length == 0) return;
            var timings = new long[steps.Length + 1];
            var amps = new int[steps.Length + 1];
            for (int i = 0; i < steps.Length; i++)
            {
                timings[i + 1] = steps[i].ms;
                amps[i + 1] = steps[i].amp <= 0 ? 0 : Mathf.Clamp((int)(steps[i].amp * 255), 1, 255);
                if (!_amplitudes && amps[i + 1] > 0) amps[i + 1] = 255;
            }
            try
            {
                using (var effect = new AndroidJavaClass("android.os.VibrationEffect"))
                using (var wave = effect.CallStatic<AndroidJavaObject>("createWaveform", timings, amps, -1))
                    _vibrator.Call("vibrate", wave);
            }
            catch (System.Exception e) { Debug.LogWarning("Entropile haptics: " + e.Message); }
        }
    }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    public sealed class WebHaptics : IHaptics
    {
        [DllImport("__Internal")] static extern void EntropileVibrate(string pattern);

        public void Play((int ms, float amp)[] steps, bool strong)
        {
            // navigator.vibrate alternates on, off, on, ... and has no amplitude: a weak step is a shorter pulse
            var parts = new System.Collections.Generic.List<int>();
            bool wantOn = true;
            foreach (var (ms, amp) in steps)
            {
                bool on = amp > 0;
                int len = on ? Mathf.Max(5, (int)(ms * Mathf.Clamp01(amp + 0.3f))) : ms;
                if (on != wantOn) { parts.Add(0); wantOn = !wantOn; }
                parts.Add(len);
                wantOn = !wantOn;
            }
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < parts.Count; i++) { if (i > 0) sb.Append(','); sb.Append(parts[i]); }
            try { EntropileVibrate(sb.ToString()); } catch { }
        }
    }
#endif

#if UNITY_IOS && !UNITY_EDITOR
    public sealed class IosHaptics : IHaptics
    {
        public void Play((int ms, float amp)[] steps, bool strong) { if (strong) Handheld.Vibrate(); }
    }
#endif
}

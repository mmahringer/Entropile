using System.Runtime.InteropServices;
using UnityEngine;

namespace Entropile.Platform
{
    /// <summary>Whether the phone's motion reaches the Sky.</summary>
    public enum TiltState
    {
        /// <summary>No motion sensor here (desktop browser, editor): drag empty sky instead.</summary>
        Unsupported,
        /// <summary>Listening, no reading yet (a desktop browser stays here).</summary>
        Waiting,
        /// <summary>iOS asks once: the next tap anywhere brings up the system question.</summary>
        NeedsTap,
        /// <summary>The player said no to motion access (on iOS: until Safari is restarted).</summary>
        Denied,
        /// <summary>Readings arrive: turning the phone looks around.</summary>
        Live,
        Off,
    }

    /// <summary>
    /// The phone's turn for the endless Sky: two endless angles in degrees in screen axes (x = turned
    /// right, y = tilted up), integrated from the gyroscope. WebGL: devicemotion via EntropileTilt.jslib
    /// (iOS asks for permission on the next tap). iOS / Android: Unity's gyroscope. Elsewhere: none.
    /// </summary>
    public interface ITilt
    {
        /// <param name="askAgain">The player switched "Look around" on: offer the iOS question again even after "not now".</param>
        void Start(bool askAgain = false);
        void Stop();
        TiltState State { get; }
        /// <summary>The turn so far; false while there is no reading.</summary>
        bool Read(out double x, out double y);
    }

    public static class TiltDevice
    {
        public static ITilt Create()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new WebTilt();
#elif (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            return new GyroTilt();
#else
            return new NoTilt();
#endif
        }
    }

    public sealed class NoTilt : ITilt
    {
        bool _on;
        public void Start(bool askAgain = false) => _on = true;
        public void Stop() => _on = false;
        public TiltState State => _on ? TiltState.Unsupported : TiltState.Off;
        public bool Read(out double x, out double y) { x = y = 0; return false; }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    public sealed class WebTilt : ITilt
    {
        [DllImport("__Internal")] static extern int EntropileTiltStart(int askAgain);
        [DllImport("__Internal")] static extern void EntropileTiltStop();
        [DllImport("__Internal")] static extern int EntropileTiltState();
        [DllImport("__Internal")] static extern double EntropileTiltX();
        [DllImport("__Internal")] static extern double EntropileTiltY();

        public void Start(bool askAgain = false) { try { EntropileTiltStart(askAgain ? 1 : 0); } catch { } }
        public void Stop() { try { EntropileTiltStop(); } catch { } }

        public TiltState State
        {
            get
            {
                int s;
                try { s = EntropileTiltState(); } catch { return TiltState.Unsupported; }
                switch (s)
                {
                    case 1: return TiltState.Waiting;
                    case 2: return TiltState.NeedsTap;
                    case 3: return TiltState.Denied;
                    case 4: return TiltState.Live;
                    case 5: return TiltState.Off;
                    default: return TiltState.Unsupported;
                }
            }
        }

        public bool Read(out double x, out double y)
        {
            x = y = 0;
            if (State != TiltState.Live) return false;
            try { x = EntropileTiltX(); y = EntropileTiltY(); return true; }
            catch { return false; }
        }
    }
#endif

#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
    /// <summary>Unity's gyroscope (legacy input), integrated per frame. Not tried on a device yet.</summary>
    public sealed class GyroTilt : ITilt
    {
        bool _on, _ok;
        double _x, _y;

        public void Start(bool askAgain = false)
        {
            _on = true;
            try { _ok = SystemInfo.supportsGyroscope; if (_ok) Input.gyro.enabled = true; }
            catch { _ok = false; }
        }

        public void Stop()
        {
            _on = false;
            try { if (_ok) Input.gyro.enabled = false; } catch { }
        }

        public TiltState State => !_on ? TiltState.Off : _ok ? TiltState.Live : TiltState.Unsupported;

        public bool Read(out double x, out double y)
        {
            if (_on && _ok)
            {
                try
                {
                    var r = Input.gyro.rotationRateUnbiased;      // rad/s about the device's axes (portrait)
                    double dt = System.Math.Min(Time.unscaledDeltaTime, 0.2f);
                    _x += -r.y * Mathf.Rad2Deg * dt;
                    _y += r.x * Mathf.Rad2Deg * dt;
                }
                catch { _ok = false; }
            }
            x = _x; y = _y;
            return _on && _ok;
        }
    }
#endif
}

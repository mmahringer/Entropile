using System;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// Where the player looks into the endless Sky (Martin, Dec 2026: "pointing your phone through the sky").
    /// The look is two endless angles in degrees: <see cref="Yaw"/> (right is positive) and
    /// <see cref="Pitch"/> (up is positive). Turning the phone adds its rotation (the platform integrates
    /// the gyroscope); a drag on empty sky adds too and flings on release. The star field moves by the
    /// look and wraps, so it never ends; the bodies stay where the game needs them and only sway a little
    /// behind the motion, to show they hang in front of the stars. Pure, so it is unit-tested without a device.
    /// </summary>
    public sealed class SkyLook
    {
        /// <summary>Degrees of turn that move the stars by one Sky width (a phone camera's field of view).</summary>
        public double DegreesPerScreen = 60;
        /// <summary>How far the bodies may sway, as a share of the Sky's width (enough to see that they hang in space).</summary>
        public double MaxSway = 0.07;
        /// <summary>Seconds the bodies take to settle back after a turn.</summary>
        public double SwaySeconds = 0.9;
        /// <summary>How long a fling glides on (seconds to lose about two thirds of its speed).</summary>
        public double FlingSeconds = 0.35;
        /// <summary>How much of a turn the bodies follow before they settle back (the stars follow all of it).</summary>
        public double BodyDepth = 0.6;

        public double Yaw { get; private set; }
        public double Pitch { get; private set; }

        double _tiltX, _tiltY;
        bool _hasTilt;
        double _smoothYaw, _smoothPitch;
        double _vYaw, _vPitch;
        bool _dragging;
        double _sampleT, _sampleYaw, _samplePitch;
        double _lastT, _lastYaw, _lastPitch;

        /// <summary>
        /// The device's turn so far, in degrees (a cumulative reading). The first reading after a pause
        /// only sets the reference, so switching tilt on never jumps the Sky.
        /// </summary>
        public void Tilt(double turnX, double turnY)
        {
            if (double.IsNaN(turnX) || double.IsNaN(turnY)) return;
            if (_hasTilt) Move(turnX - _tiltX, turnY - _tiltY);
            _tiltX = turnX; _tiltY = turnY;
            _hasTilt = true;
        }

        /// <summary>Tilt is off or paused: the next reading starts afresh.</summary>
        public void PauseTilt() => _hasTilt = false;

        public void DragStart(double now)
        {
            _dragging = true;
            _vYaw = _vPitch = 0;
            _sampleT = _lastT = now;
            _sampleYaw = _lastYaw = Yaw;
            _samplePitch = _lastPitch = Pitch;
        }

        /// <summary>
        /// The finger moved the stars by (dx, dy) Sky widths (right and down positive): the stars follow the
        /// finger, so the look goes the other way.
        /// </summary>
        public void DragBy(double dx, double dy, double now)
        {
            if (!_dragging) return;
            Move(-dx * DegreesPerScreen, dy * DegreesPerScreen);
            if (now - _lastT > 0.03)                    // a sample a frame or two old gives the speed on release
            {
                _sampleT = _lastT; _sampleYaw = _lastYaw; _samplePitch = _lastPitch;
                _lastT = now; _lastYaw = Yaw; _lastPitch = Pitch;
            }
        }

        public void DragEnd(double now)
        {
            if (!_dragging) return;
            _dragging = false;
            double dt = now - _sampleT;
            if (dt <= 0.005 || dt > 0.25) { _vYaw = _vPitch = 0; return; }   // held still before letting go
            _vYaw = (Yaw - _sampleYaw) / dt;
            _vPitch = (Pitch - _samplePitch) / dt;
            double max = DegreesPerScreen * 6;          // at most six screens a second
            double sp = Math.Sqrt(_vYaw * _vYaw + _vPitch * _vPitch);
            if (sp > max) { _vYaw *= max / sp; _vPitch *= max / sp; }
        }

        /// <summary>Per frame, in real seconds: a fling glides out, the bodies settle.</summary>
        public void Step(double dt)
        {
            if (dt <= 0) return;
            dt = Math.Min(dt, 0.25);
            if (!_dragging && (_vYaw != 0 || _vPitch != 0))
            {
                Move(_vYaw * dt, _vPitch * dt);
                double k = Math.Exp(-dt / FlingSeconds);
                _vYaw *= k; _vPitch *= k;
                if (Math.Abs(_vYaw) + Math.Abs(_vPitch) < 0.5) _vYaw = _vPitch = 0;
            }
            double f = 1 - Math.Exp(-dt / SwaySeconds);
            _smoothYaw += (Yaw - _smoothYaw) * f;
            _smoothPitch += (Pitch - _smoothPitch) * f;
        }

        void Move(double dYaw, double dPitch)
        {
            Yaw += dYaw;
            Pitch += dPitch;            // never wrapped here: the layers wrap by their own tile sizes
        }

        /// <summary>Pixels the stars of a layer have moved (right and down positive) on a Sky <paramref name="width"/> wide.</summary>
        public (double x, double y) Shift(double width, double depth = 1)
        {
            double ppd = width / DegreesPerScreen * depth;
            return (-Yaw * ppd, Pitch * ppd);
        }

        /// <summary>
        /// Where a wrapping tile of <paramref name="tileW"/> × <paramref name="tileH"/> starts on screen: the
        /// offset into a layer two tiles wide and high, in [0, tile).
        /// </summary>
        public (double x, double y) TileOffset(double width, double tileW, double tileH, double depth = 1)
        {
            var (sx, sy) = Shift(width, depth);
            return (Wrap(-sx, tileW), Wrap(-sy, tileH));
        }

        /// <summary>
        /// The bodies' sway in pixels: they lag a little behind a turn and settle back, never more than
        /// <see cref="MaxSway"/> of the width, so every node stays where the finger expects it.
        /// </summary>
        public (double x, double y) Sway(double width)
        {
            double ppd = width / DegreesPerScreen;
            double max = MaxSway * width;
            double x = -(Yaw - _smoothYaw) * ppd * BodyDepth, y = (Pitch - _smoothPitch) * ppd * BodyDepth;
            return (Clamp(x, max), Clamp(y, max));
        }

        public static double Wrap(double v, double period)
        {
            if (period <= 0) return 0;
            double r = v % period;
            return r < 0 ? r + period : r;
        }

        static double Clamp(double v, double max) => v > max ? max : v < -max ? -max : v;
    }
}

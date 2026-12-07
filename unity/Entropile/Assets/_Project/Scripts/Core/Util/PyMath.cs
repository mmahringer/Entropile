using System;
using System.Collections.Generic;

namespace Entropile.Core.Util
{
    /// <summary>
    /// Arithmetic helpers that reproduce Python's results bit for bit, so the C# core and
    /// balance_sim.py give identical traces (tools/parity).
    /// </summary>
    public static class PyMath
    {
        public static readonly double Ln10 = Math.Log(10);
        public static readonly double Ln2 = Math.Log(2);

        /// <summary>
        /// Python 3.12+ <c>sum()</c> over floats: Neumaier-compensated summation, exactly as
        /// CPython's builtin does it. A plain left-to-right loop differs in the last bits.
        /// </summary>
        public struct Sum
        {
            double _s, _c;

            public void Add(double x)
            {
                double t = _s + x;
                if (Math.Abs(_s) >= Math.Abs(x)) _c += (_s - t) + x;
                else _c += (x - t) + _s;
                _s = t;
            }

            public double Value => (_c != 0.0 && !double.IsInfinity(_c) && !double.IsNaN(_c)) ? _s + _c : _s;
        }

        public static double SumOf(IReadOnlyList<double> xs)
        {
            var s = new Sum();
            for (int i = 0; i < xs.Count; i++) s.Add(xs[i]);
            return s.Value;
        }
    }
}

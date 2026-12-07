using System;
using System.Collections.Generic;
using System.Numerics;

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

        /// <summary>
        /// Python's <c>round(x, ndigits)</c>: rounds the exact binary value half to even at the
        /// decimal digit, then returns the nearest double. Math.Round can differ in the last digit.
        /// </summary>
        public static double Round(double x, int ndigits)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) || x == 0) return x;
            long bits = BitConverter.DoubleToInt64Bits(x);
            bool neg = bits < 0;
            int exp = (int)((bits >> 52) & 0x7FF);
            long man = bits & 0xFFFFFFFFFFFFFL;
            if (exp == 0) exp = 1; else man |= 1L << 52;
            exp -= 1075;                                  // x = man * 2^exp
            BigInteger scale = BigInteger.Pow(10, ndigits);
            BigInteger num = new BigInteger(man) * scale, den = BigInteger.One;
            if (exp >= 0) num <<= exp; else den <<= -exp;
            BigInteger q = BigInteger.DivRem(num, den, out BigInteger rem);
            int cmp = (rem * 2).CompareTo(den);
            if (cmp > 0 || (cmp == 0 && !q.IsEven)) q += 1;
            double r = (double)q / (double)scale;        // both exact for the sizes used here
            return neg ? -r : r;
        }

        /// <summary>log2 as exponent + log of the mantissa (within an ulp of C's log2).</summary>
        public static double Log2(double x)
        {
            if (!(x > 0) || double.IsInfinity(x)) return Math.Log(x) / Ln2;
            long bits = BitConverter.DoubleToInt64Bits(x);
            int exp = (int)((bits >> 52) & 0x7FF);
            if (exp == 0) return Math.Log(x) / Ln2;      // subnormal: not needed here
            double m = BitConverter.Int64BitsToDouble((bits & 0xFFFFFFFFFFFFFL) | (1023L << 52));   // [1, 2)
            return (exp - 1023) + Math.Log(m) / Ln2;
        }

        public static double SumOf(IReadOnlyList<double> xs)
        {
            var s = new Sum();
            for (int i = 0; i < xs.Count; i++) s.Add(xs[i]);
            return s.Value;
        }
    }
}

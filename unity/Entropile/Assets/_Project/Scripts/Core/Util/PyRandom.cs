namespace Entropile.Core.Util
{
    /// <summary>
    /// Python's <c>random.Random(seed)</c> (MT19937 with CPython's seeding, <c>random()</c> and
    /// <c>randrange()</c>), so journey bot runs draw the same attendance as balance_sim.py.
    /// The game itself never needs this: universes are deterministic, and only the bot's
    /// check-in schedule is random.
    /// </summary>
    public sealed class PyRandom
    {
        const int N = 624, M = 397;
        readonly uint[] _mt = new uint[N];
        int _mti = N + 1;

        public PyRandom(long seed)
        {
            // CPython: the absolute value of an int seed, as 32-bit words, least significant first
            ulong a = (ulong)(seed < 0 ? -seed : seed);
            var key = new System.Collections.Generic.List<uint>();
            do { key.Add((uint)(a & 0xffffffffUL)); a >>= 32; } while (a != 0);
            InitByArray(key.ToArray());
        }

        void InitGenrand(uint s)
        {
            _mt[0] = s;
            for (_mti = 1; _mti < N; _mti++)
                _mt[_mti] = 1812433253U * (_mt[_mti - 1] ^ (_mt[_mti - 1] >> 30)) + (uint)_mti;
        }

        void InitByArray(uint[] key)
        {
            InitGenrand(19650218U);
            int i = 1, j = 0;
            for (int k = N > key.Length ? N : key.Length; k > 0; k--)
            {
                _mt[i] = (_mt[i] ^ ((_mt[i - 1] ^ (_mt[i - 1] >> 30)) * 1664525U)) + key[j] + (uint)j;
                i++; j++;
                if (i >= N) { _mt[0] = _mt[N - 1]; i = 1; }
                if (j >= key.Length) j = 0;
            }
            for (int k = N - 1; k > 0; k--)
            {
                _mt[i] = (_mt[i] ^ ((_mt[i - 1] ^ (_mt[i - 1] >> 30)) * 1566083941U)) - (uint)i;
                i++;
                if (i >= N) { _mt[0] = _mt[N - 1]; i = 1; }
            }
            _mt[0] = 0x80000000U;
        }

        public uint NextUInt32()
        {
            uint y;
            if (_mti >= N)
            {
                int kk;
                for (kk = 0; kk < N - M; kk++)
                {
                    y = (_mt[kk] & 0x80000000U) | (_mt[kk + 1] & 0x7fffffffU);
                    _mt[kk] = _mt[kk + M] ^ (y >> 1) ^ ((y & 1U) != 0 ? 0x9908b0dfU : 0U);
                }
                for (; kk < N - 1; kk++)
                {
                    y = (_mt[kk] & 0x80000000U) | (_mt[kk + 1] & 0x7fffffffU);
                    _mt[kk] = _mt[kk + (M - N)] ^ (y >> 1) ^ ((y & 1U) != 0 ? 0x9908b0dfU : 0U);
                }
                y = (_mt[N - 1] & 0x80000000U) | (_mt[0] & 0x7fffffffU);
                _mt[N - 1] = _mt[M - 1] ^ (y >> 1) ^ ((y & 1U) != 0 ? 0x9908b0dfU : 0U);
                _mti = 0;
            }
            y = _mt[_mti++];
            y ^= y >> 11;
            y ^= (y << 7) & 0x9d2c5680U;
            y ^= (y << 15) & 0xefc60000U;
            y ^= y >> 18;
            return y;
        }

        /// <summary><c>random.random()</c>: 53-bit float in [0, 1).</summary>
        public double Random()
        {
            uint a = NextUInt32() >> 5, b = NextUInt32() >> 6;
            return (a * 67108864.0 + b) * (1.0 / 9007199254740992.0);
        }

        /// <summary><c>random.getrandbits(k)</c> for 1 ≤ k ≤ 32.</summary>
        public uint GetRandBits(int k) => NextUInt32() >> (32 - k);

        /// <summary><c>random.randrange(start, stop)</c> (Python 3.12+: rejection sampling on getrandbits).</summary>
        public int RandRange(int start, int stop)
        {
            int n = stop - start;
            int k = 0;
            for (int v = n; v > 0; v >>= 1) k++;
            uint r = GetRandBits(k);
            while (r >= (uint)n) r = GetRandBits(k);
            return start + (int)r;
        }
    }
}

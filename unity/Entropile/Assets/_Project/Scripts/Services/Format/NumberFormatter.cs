using System;
using System.Globalization;

namespace Entropile.Services.Format
{
    public enum Notation { Exponent, Scientific, Named }

    /// <summary>
    /// One place for every number on screen (implementation concept 4): Order as "10^87",
    /// Meaning as an integer percentage, Light in short form ("2.4K"). Invariant culture inside,
    /// so a German phone shows the same digits as the screenshots.
    /// </summary>
    public static class NumberFormatter
    {
        static readonly string[] Short = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };
        static readonly string[] Named = { "", "thousand", "million", "billion", "trillion", "quadrillion", "quintillion",
                                           "sextillion", "septillion", "octillion", "nonillion", "decillion" };

        /// <summary>Order from its log10: "10^87" (exponent), "4.2e87" (scientific), "4.2 octovigintillion"-style (named, short scale where known).</summary>
        public static string Order(double log10, Notation n = Notation.Exponent)
        {
            if (log10 <= 0) return "1";
            switch (n)
            {
                case Notation.Scientific:
                    double e = Math.Floor(log10);
                    return Math.Pow(10, log10 - e).ToString("0.0", CultureInfo.InvariantCulture) + "e" + e.ToString("0", CultureInfo.InvariantCulture);
                case Notation.Named:
                    int group = (int)Math.Floor(log10 / 3);
                    string word = IllionName(group);
                    if (word != null)
                        return (Math.Pow(10, log10 - group * 3)).ToString("0.#", CultureInfo.InvariantCulture) + (group > 0 ? " " + word : "");
                    goto case Notation.Scientific;
                default:
                    return "10^" + Math.Floor(log10).ToString("0", CultureInfo.InvariantCulture);
            }
        }

        static readonly string[] Units = { "", "un", "duo", "tre", "quattuor", "quin", "sex", "septen", "octo", "novem" };
        static readonly string[] Tens = { "", "dec", "vigint", "trigint", "quadragint", "quinquagint", "sexagint", "septuagint", "octogint", "nonagint" };

        /// <summary>
        /// The short-scale name of 1000^group: "thousand", "million", ... "decillion", "undecillion", ... "nonagintillion",
        /// "novemnonagintillion", "centillion" (10^303). Null past the centillion.
        /// </summary>
        public static string IllionName(int group)
        {
            if (group < 0) return null;
            if (group < Named.Length) return Named[group];
            int n = group - 1;                            // million = 1, decillion = 10, vigintillion = 20, ...
            if (n == 100) return "centillion";
            if (n > 100) return null;
            return Units[n % 10] + Tens[n / 10] + "illion";
        }

        /// <summary>
        /// A ridiculous number from its log10, always in words while words exist: "4.27 trigintillion", past the
        /// centillion "4.27e350". Two decimals so it visibly counts (the lives counter on the HUD).
        /// </summary>
        public static string Huge(double log10)
        {
            if (double.IsNaN(log10) || log10 < 0) return "0";
            if (log10 < 3) return Math.Floor(Math.Pow(10, log10)).ToString("0", CultureInfo.InvariantCulture);
            int group = (int)Math.Floor(log10 / 3);
            string word = IllionName(group);
            if (word == null)
            {
                double e = Math.Floor(log10);
                return Math.Pow(10, log10 - e).ToString("0.00", CultureInfo.InvariantCulture) + "e" + e.ToString("0", CultureInfo.InvariantCulture);
            }
            double m = Math.Pow(10, log10 - group * 3);
            return m.ToString(m < 10 ? "0.00" : m < 100 ? "0.0" : "0", CultureInfo.InvariantCulture) + " " + word;
        }

        /// <summary>Meaning as a whole percentage ("137 %"), never decimals.</summary>
        public static string Percent(double share) => Math.Round(share * 100, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture) + " %";

        /// <summary>Light, Constants: "950", "2.4K", "13M".</summary>
        public static string ShortNumber(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return "-";
            if (Math.Abs(x) < 1000) return Math.Floor(x).ToString("0", CultureInfo.InvariantCulture);
            int g = (int)Math.Floor(Math.Log10(Math.Abs(x)) / 3);
            if (g >= Short.Length) return x.ToString("0.0e0", CultureInfo.InvariantCulture);
            double v = x / Math.Pow(1000, g);
            return (v < 10 ? v.ToString("0.0", CultureInfo.InvariantCulture) : Math.Floor(v).ToString("0", CultureInfo.InvariantCulture)) + Short[g];
        }

        /// <summary>Like <see cref="ShortNumber"/>, with one decimal below 10 ("2.4"): rates and small bursts of Light.</summary>
        public static string Fine(double x) =>
            Math.Abs(x) < 10 && !double.IsNaN(x) ? (Math.Floor(x * 10) / 10).ToString("0.0", CultureInfo.InvariantCulture) : ShortNumber(x);

        /// <summary>Away time on the return screen: "40 min", "6 h", "2 days".</summary>
        public static string Duration(double seconds)
        {
            if (seconds < 3600) return Math.Max(1, Math.Round(seconds / 60)).ToString("0", CultureInfo.InvariantCulture) + " min";
            if (seconds < 2 * 86400) return Math.Round(seconds / 3600).ToString("0", CultureInfo.InvariantCulture) + " h";
            return Math.Round(seconds / 86400).ToString("0", CultureInfo.InvariantCulture) + " days";
        }
    }
}

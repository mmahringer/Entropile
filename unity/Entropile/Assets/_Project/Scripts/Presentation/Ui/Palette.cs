using Entropile.Core.Universe;
using UnityEngine;

namespace Entropile.Presentation.Ui
{
    /// <summary>Colours of the mockups (mockups/src/style.css) and the era LUT (blue-white → gold → amber → red → black).</summary>
    public static class Palette
    {
        public static readonly Color Bg = Hex(0x06070c), Ink = Hex(0xece6d8), Mute = Hex(0x9a97a3), Faint = Hex(0x5d5b66);
        public static readonly Color Gold = Hex(0xf2c46d), Amber = Hex(0xe8893a), Red = Hex(0xc4412f), Blue = Hex(0xcfe3ff);
        public static readonly Color Star = Hex(0xe6dcc0), Life = Hex(0x7fe0c4), Mind = Hex(0xb9a6ff), Arch = Hex(0xa9c7d6);

        static readonly Color[] Era = { Blue, Gold, Amber, Red, Hex(0x1a0f10) };

        /// <param name="t">0 at the Big Bang, 1 at Heat Death (Eras.PaletteT).</param>
        public static Color EraTint(double t)
        {
            float x = Mathf.Clamp01((float)t) * (Era.Length - 1);
            int i = Mathf.Min(Era.Length - 2, (int)x);
            return Color.Lerp(Era[i], Era[i + 1], x - i);
        }

        public static Color Tier(Form f)
        {
            switch (f)
            {
                case Form.S: return Star;
                case Form.P: return Blue;
                case Form.L: return Life;
                case Form.M: return Mind;
                case Form.A: return Arch;
                case Form.RD: return Red;
                case Form.SN: return Gold;
                case Form.BH: return Faint;
                default: return Mute;
            }
        }

        public static Color WithAlpha(Color c, float a) { c.a = a; return c; }

        static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
    }
}

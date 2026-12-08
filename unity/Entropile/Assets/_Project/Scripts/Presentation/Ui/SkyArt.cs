using System;
using Entropile.Core.Universe;
using UnityEngine;
using UnityEngine.UIElements;

namespace Entropile.Presentation.Ui
{
    /// <summary>
    /// The Sky's art (mockups 06–19), ported from the mockup renderer (mockups/src/draw.js) to Painter2D:
    /// a soft glow under every body, star clusters for Stars, little systems with orbits for Planets, a
    /// living sphere for Life, a wire constellation for Minds, crystals for Archives, and the later Forms.
    /// Sizes are the mockups' points at a 430 pt wide screen, scaled by <c>s</c>. Every shape is seeded by
    /// its node, so a node keeps its look while it lives. Radial gradients are layered discs.
    /// </summary>
    public static class SkyArt
    {
        /// <summary>A tiny seeded generator (mulberry32, as in draw.js): no allocation per frame.</summary>
        public struct Rng
        {
            uint _s;
            public Rng(int seed) { _s = (uint)seed * 2654435761u + 0x9E3779B9u; }
            public float Next()
            {
                _s += 0x6D2B79F5u;
                uint t = _s;
                t = (t ^ (t >> 15)) * (1u | t);
                t ^= t + (t ^ (t >> 7)) * (61u | t);
                return ((t ^ (t >> 14)) >> 0) / 4294967296f;
            }
        }

        public static Color Hex(int rgb, float a = 1) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        static Color A(Color c, float a) { c.a = a; return c; }

        public static void Disc(Painter2D p, Vector2 c, float r, Color col)
        {
            p.fillColor = col;
            p.BeginPath(); p.Arc(c, r, Angle.Degrees(0f), Angle.Degrees(360f)); p.Fill();
        }

        static void Ring(Painter2D p, Vector2 c, float r, Color col, float w)
        {
            p.strokeColor = col; p.lineWidth = w;
            p.BeginPath(); p.Arc(c, r, Angle.Degrees(0f), Angle.Degrees(360f)); p.Stroke();
        }

        /// <summary>A radial glow: discs from wide and faint to small, adding up to <paramref name="a"/> in the middle.</summary>
        public static void Glow(Painter2D p, Vector2 c, float r, Color col, float a)
        {
            const int layers = 4;
            for (int k = layers; k >= 1; k--)
                Disc(p, c, r * k / layers, A(col, a / layers * 0.9f));
        }

        /// <summary>An ellipse as a closed polyline, rotated by <paramref name="rot"/> radians.</summary>
        public static void Ellipse(Painter2D p, Vector2 c, float rx, float ry, float rot)
        {
            const int n = 36;
            float cs = Mathf.Cos(rot), sn = Mathf.Sin(rot);
            p.BeginPath();
            for (int i = 0; i <= n; i++)
            {
                float t = i * Mathf.PI * 2 / n;
                float x = Mathf.Cos(t) * rx, y = Mathf.Sin(t) * ry;
                var q = new Vector2(c.x + x * cs - y * sn, c.y + x * sn + y * cs);
                if (i == 0) p.MoveTo(q); else p.LineTo(q);
            }
        }

        /// <summary>A dashed circle (mockup 08: the nodes of the chain being woven).</summary>
        public static void DashedRing(Painter2D p, Vector2 c, float r, Color col, float w = 1f)
        {
            p.strokeColor = col; p.lineWidth = w;
            int n = Mathf.Max(8, (int)(r * 2 * Mathf.PI / 7));
            for (int i = 0; i < n; i++)
            {
                float a0 = 360f * i / n, a1 = a0 + 360f / n * 0.45f;
                p.BeginPath(); p.Arc(c, r, Angle.Degrees(a0), Angle.Degrees(a1)); p.Stroke();
            }
        }

        // ---- bodies ------------------------------------------------------------------------------------

        /// <summary>Draws one node of a tier. <paramref name="tint"/> carries era and heat; <paramref name="a"/> its fade.</summary>
        public static void Body(Painter2D p, Form tier, Vector2 c, float s, int seed, Color tint, float tintShare, float a, double clock)
        {
            var r = new Rng(seed);
            Color T(int rgb) => Color.Lerp(Hex(rgb), tint, tintShare);
            float breathe = 1 + 0.04f * Mathf.Sin((float)(clock * 0.8 + seed));
            switch (tier)
            {
                case Form.S: Cluster(p, ref r, c, s, T(0xe6dcc0), a, breathe); break;
                case Form.P: System(p, ref r, c, s, T(0xf2c46d), a, clock); break;
                case Form.L: Bio(p, c, s * breathe, T(0x7fe0c4), a); break;
                case Form.M: Mind(p, ref r, c, s, T(0xb9a6ff), a); break;
                case Form.A: Arch(p, ref r, c, s, T(0xa9c7d6), a); break;
                case Form.RD: Dwarf(p, c, s * breathe, a); break;
                case Form.SN: Nova(p, c, s, a, clock + seed); break;
                case Form.BH: Hole(p, c, s, a); break;
                default: Glow(p, c, 26 * s, T(0x9a97a3), 0.3f * a); Disc(p, c, 3 * s, A(T(0xcfe3ff), a)); break;
            }
        }

        static void Cluster(Painter2D p, ref Rng r, Vector2 c, float s, Color col, float a, float breathe)
        {
            Glow(p, c, 40 * s * breathe, col, 0.3f * a);
            for (int i = 0; i < 14; i++)
            {
                float alpha = 0.6f + r.Next() * 0.4f;
                var q = new Vector2(c.x + (r.Next() - 0.5f) * 36 * s, c.y + (r.Next() - 0.5f) * 36 * s);
                Disc(p, q, (r.Next() * 1.8f + 0.6f) * s, A(col, alpha * a));
            }
        }

        static void System(Painter2D p, ref Rng r, Vector2 c, float s, Color col, float a, double clock)
        {
            float tilt = -0.3f + (r.Next() - 0.5f) * 0.3f;
            Glow(p, c, 34 * s, col, 0.45f * a);
            p.strokeColor = Hex(0xe6dcc0, 0.35f * a); p.lineWidth = 1f;
            foreach (var rr in new[] { 14f, 22f, 30f }) { Ellipse(p, c, rr * s, rr * 0.45f * s, tilt); p.Stroke(); }
            Disc(p, c, 5 * s, A(col, a));
            // a moon on the middle orbit, slowly going round
            float t = (float)(clock * 0.15) + r.Next() * 6.28f;
            float mx = Mathf.Cos(t) * 22 * s, my = Mathf.Sin(t) * 22 * 0.45f * s;
            float cs = Mathf.Cos(tilt), sn = Mathf.Sin(tilt);
            Disc(p, new Vector2(c.x + mx * cs - my * sn, c.y + mx * sn + my * cs), 2.2f * s, Hex(0xcfe3ff, a));
        }

        static void Bio(Painter2D p, Vector2 c, float s, Color col, float a)
        {
            Glow(p, c, 46 * s, col, 0.45f * a);
            Disc(p, c, 13 * s, Color.Lerp(Hex(0x1d6b5c, a), A(col, a), 0.35f));
            Disc(p, new Vector2(c.x - 2 * s, c.y - 2 * s), 10 * s, A(Color.Lerp(Hex(0x1d6b5c), col, 0.75f), a));
            Disc(p, new Vector2(c.x - 4 * s, c.y - 4 * s), 5 * s, Hex(0xbff5e4, 0.8f * a));
        }

        static readonly Vector2[] MindPts = new Vector2[7];

        static void Mind(Painter2D p, ref Rng r, Vector2 c, float s, Color col, float a)
        {
            Glow(p, c, 44 * s, col, 0.35f * a);
            var pts = MindPts;
            for (int i = 0; i < 7; i++) pts[i] = new Vector2(c.x + (r.Next() - 0.5f) * 56 * s, c.y + (r.Next() - 0.5f) * 46 * s);
            p.strokeColor = A(col, 0.55f * a); p.lineWidth = 0.8f;
            for (int i = 0; i < 7; i++)
                for (int j = i + 1; j < 7; j++)
                    if (r.Next() < 0.45f) { p.BeginPath(); p.MoveTo(pts[i]); p.LineTo(pts[j]); p.Stroke(); }
            for (int i = 0; i < 7; i++) Disc(p, pts[i], 1.8f * s, Hex(0xe2d9ff, a));
        }

        static void Arch(Painter2D p, ref Rng r, Vector2 c, float s, Color col, float a)
        {
            Glow(p, c, 40 * s, col, 0.3f * a);
            float flip = r.Next() < 0.5f ? 1 : -1;
            Crystal(p, c, s, flip, new[] { 0f, -18, 8, 0, 0, 14, -8, 0 }, a);
            Crystal(p, c, s, flip, new[] { 10f, -6, 16, 4, 10, 12, 5, 3 }, a);
        }

        static void Crystal(Painter2D p, Vector2 c, float s, float flip, float[] q, float a)
        {
            p.BeginPath();
            for (int i = 0; i < 4; i++)
            {
                var v = new Vector2(c.x + q[i * 2] * s * flip, c.y + q[i * 2 + 1] * s);
                if (i == 0) p.MoveTo(v); else p.LineTo(v);
            }
            p.ClosePath();
            p.fillColor = Hex(0xa9c7d6, 0.22f * a); p.Fill();
            p.strokeColor = Hex(0xc8e1eb, 0.8f * a); p.lineWidth = 1f; p.Stroke();
        }

        static void Dwarf(Painter2D p, Vector2 c, float s, float a)
        {
            Glow(p, c, 30 * s, Hex(0xe8893a), 0.45f * a);
            Disc(p, c, 6 * s, Hex(0xd9503a, a));
        }

        static void Nova(Painter2D p, Vector2 c, float s, float a, double t)
        {
            float pulse = 0.85f + 0.15f * Mathf.Sin((float)(t * 3));
            Glow(p, c, 60 * s * pulse, Hex(0xf2c46d), 0.45f * a);
            p.strokeColor = Hex(0xffecbe, 0.55f * a); p.lineWidth = 1f;
            for (int i = 0; i < 12; i++)
            {
                float ang = i * Mathf.PI / 6, inner = 9 * s, outer = (i % 2 == 1 ? 22 : 35) * s * pulse;
                p.BeginPath();
                p.MoveTo(new Vector2(c.x + Mathf.Cos(ang) * inner, c.y + Mathf.Sin(ang) * inner));
                p.LineTo(new Vector2(c.x + Mathf.Cos(ang) * outer, c.y + Mathf.Sin(ang) * outer));
                p.Stroke();
            }
            Disc(p, c, 4 * s, Hex(0xffffff, a));
        }

        static void Hole(Painter2D p, Vector2 c, float s, float a)
        {
            Glow(p, c, 46 * s, Hex(0xe8893a), 0.35f * a);
            p.strokeColor = Hex(0xf2c46d, 0.8f * a); p.lineWidth = 2f;
            Ellipse(p, c, 20 * s, 7 * s, -0.2f); p.Stroke();
            Disc(p, c, 10 * s, Hex(0x000000, a));
            Ring(p, c, 11 * s, Hex(0xffdca0, 0.6f * a), 1f);
        }

        /// <summary>A memory of the final universe (mockup 42): a soft light, hot ones ringed in amber.</summary>
        public static void Memory(Painter2D p, Vector2 c, float s, Color col, bool hot, float a)
        {
            Glow(p, c, (hot ? 60 : 40) * s, col, (hot ? 0.55f : 0.4f) * a);
            Disc(p, c, (hot ? 7 : 5) * s, A(col, a));
            if (hot) DashedRing(p, c, 18 * s, Hex(0xe8893a, 0.7f * a));
        }

        // ---- Threads -------------------------------------------------------------------------------------

        /// <summary>A Thread as gentle curves through its nodes, with a soft glow under it (draw.js thread()).</summary>
        public static void Thread(Painter2D p, Vector2[] pts, int count, Color col, float width, float a)
        {
            if (count < 2) return;
            Curve(p, pts, count); p.strokeColor = A(col, 0.16f * a); p.lineWidth = width * 4.5f; p.Stroke();
            Curve(p, pts, count); p.strokeColor = A(col, 0.28f * a); p.lineWidth = width * 2.2f; p.Stroke();
            Curve(p, pts, count); p.strokeColor = A(col, a); p.lineWidth = width; p.Stroke();
        }

        /// <summary>The point at <paramref name="t"/> (0..1) along the curve <see cref="Thread"/> draws through the points.</summary>
        public static Vector2 CurvePoint(Vector2[] pts, int count, float t)
        {
            if (count < 2) return count == 1 ? pts[0] : default;
            float x = Mathf.Clamp01(t) * (count - 1);
            int i = Mathf.Min((int)x, count - 2);
            float u = x - i;
            Vector2 a = pts[i], b = pts[i + 1];
            var ctrl = new Vector2((a.x + b.x) / 2 + (b.y - a.y) * 0.18f, (a.y + b.y) / 2 - (b.x - a.x) * 0.18f);
            float w0 = (1 - u) * (1 - u), w1 = 2 * (1 - u) * u, w2 = u * u;
            return new Vector2(w0 * a.x + w1 * ctrl.x + w2 * b.x, w0 * a.y + w1 * ctrl.y + w2 * b.y);
        }

        /// <summary>A four-pointed glint (a rested tier waiting for a tap, a mote's head).</summary>
        public static void Glint(Painter2D p, Vector2 c, float r, Color col)
        {
            p.strokeColor = col; p.lineWidth = Mathf.Max(1f, r * 0.18f);
            p.BeginPath(); p.MoveTo(new Vector2(c.x - r, c.y)); p.LineTo(new Vector2(c.x + r, c.y)); p.Stroke();
            p.BeginPath(); p.MoveTo(new Vector2(c.x, c.y - r)); p.LineTo(new Vector2(c.x, c.y + r)); p.Stroke();
            Disc(p, c, r * 0.22f, col);
        }

        static void Curve(Painter2D p, Vector2[] pts, int count)
        {
            p.BeginPath();
            p.MoveTo(pts[0]);
            for (int i = 1; i < count; i++)
            {
                Vector2 a = pts[i - 1], b = pts[i];
                var ctrl = new Vector2((a.x + b.x) / 2 + (b.y - a.y) * 0.18f, (a.y + b.y) / 2 - (b.x - a.x) * 0.18f);
                p.QuadraticCurveTo(ctrl, b);
            }
        }

        // ---- the backdrop ------------------------------------------------------------------------------

        /// <summary>The era of the sky's colours (draw.js PAL): blue-white, gold, amber, red, infrared.</summary>
        public enum Era { Blue, Gold, Amber, Red, Ir }

        public static Era EraOf(double paletteT) =>
            paletteT < 0.2 ? Era.Blue : paletteT < 0.45 ? Era.Gold : paletteT < 0.7 ? Era.Amber : paletteT < 0.9 ? Era.Red : Era.Ir;

        static readonly int[][] StarColors =
        {
            new[] { 0xcfe3ff, 0xffffff, 0xf2c46d }, new[] { 0xf2c46d, 0xffe9b8, 0xe6dcc0 }, new[] { 0xe8893a, 0xf2c46d, 0xc4412f },
            new[] { 0xc4412f, 0xe8893a, 0x7a1d18 }, new[] { 0x5a1a1a, 0x3a1012, 0x7a2a20 },
        };

        /// <summary>The era's light around the field: fixed to the screen, it does not move when the player looks around.</summary>
        public static void Backdrop(Painter2D p, float w, float h, Era era)
        {
            float s = w / 430f;
            Vector2 P(float x, float y) => new Vector2(x * s, y * h / 932f);
            switch (era)
            {
                case Era.Blue: Glow(p, P(200, 350), 420 * s, Hex(0x1f2a48), 0.6f); Glow(p, P(350, 650), 300 * s, Hex(0x3a2414), 0.25f); break;
                case Era.Gold: Glow(p, P(200, 330), 420 * s, Hex(0x2c2616), 0.7f); Glow(p, P(320, 620), 320 * s, Hex(0x1f2a48), 0.35f); break;
                case Era.Amber: Glow(p, P(215, 600), 520 * s, Hex(0x4a2210), 0.7f); Glow(p, P(215, 300), 300 * s, Hex(0x2a1c14), 0.5f); break;
                case Era.Red: Glow(p, P(215, 700), 600 * s, Hex(0x6a1812), 0.8f); Glow(p, P(215, 420), 380 * s, Hex(0xc4412f), 0.22f); break;
                default: Glow(p, P(215, 600), 560 * s, Hex(0x2a0a0c), 0.9f); break;
            }
        }

        /// <summary>
        /// One layer of the endless star field: a tile of <paramref name="tw"/> × <paramref name="th"/> that
        /// repeats without a seam, drawn twice across and twice down (the layer is moved by less than a tile,
        /// so a screen never sees past it). The far layer has many faint stars; the near one fewer, brighter
        /// stars and the nebulae of mockup 06. <paramref name="screens"/> is the tile's area in screens, so
        /// the density stays that of the mockups.
        /// </summary>
        public static void StarTile(Painter2D p, float tw, float th, float s, Era era, int seed, bool near, float screens)
        {
            var r = new Rng(seed * 31 + (near ? 17 : 5));
            if (near && era != Era.Ir)
            {
                int clouds = Mathf.Max(2, Mathf.RoundToInt(2 * screens));
                for (int i = 0; i < clouds; i++)
                {
                    var col = Hex(era == Era.Red ? (i % 2 == 0 ? 0x7a3a3a : 0x8a4a30) : (i % 2 == 0 ? 0x7d8fd0 : 0x9a80c8));
                    var c = new Vector2(r.Next() * tw, r.Next() * th);
                    for (int k = 0; k < 7; k++)
                    {
                        var at = new Vector2(c.x + (r.Next() - 0.5f) * 70 * s, c.y + (r.Next() - 0.5f) * 50 * s);
                        float rad = (40 + r.Next() * 40) * s;
                        for (int cx = -1; cx <= 1; cx++)          // the copy one tile back covers the seam at 0
                            for (int cy = -1; cy <= 1; cy++)
                            {
                                var q = new Vector2(at.x + cx * tw, at.y + cy * th);
                                if (q.x + rad < 0 || q.y + rad < 0) continue;
                                Glow(p, q, rad, col, 0.33f);
                            }
                    }
                }
            }
            bool big = era == Era.Red || era == Era.Ir;
            int n = Mathf.RoundToInt((big ? 120 : 300) * (near ? 0.3f : 0.7f) * screens);
            var cols = StarColors[(int)era];
            float max = (big ? 2f : 1.2f) * (near ? 1.35f : 0.85f), alpha = (big ? 0.4f : 0.6f) * (near ? 1.1f : 0.9f);
            for (int i = 0; i < n; i++)
            {
                float al = Mathf.Min(1f, alpha * (0.3f + r.Next() * 0.7f));
                var col = Hex(cols[(int)(r.Next() * cols.Length) % cols.Length], al);
                float x = r.Next() * tw, y = r.Next() * th, rad = (r.Next() * max + 0.55f) * s;
                for (int cx = 0; cx <= 1; cx++)
                    for (int cy = 0; cy <= 1; cy++)
                        Disc(p, new Vector2(x + cx * tw, y + cy * th), rad, col);
            }
            if (!near) return;
            // a few bright stars with a glow and a glint: landmarks that show the Sky moving when the phone turns
            int bright = Mathf.Max(3, Mathf.RoundToInt(4 * screens));
            for (int i = 0; i < bright; i++)
            {
                var col = Hex(cols[(int)(r.Next() * cols.Length) % cols.Length]);
                float x = r.Next() * tw, y = r.Next() * th, size = (0.8f + r.Next() * 0.7f) * s;
                for (int cx = 0; cx <= 1; cx++)
                    for (int cy = 0; cy <= 1; cy++)
                    {
                        var c = new Vector2(x + cx * tw, y + cy * th);
                        Glow(p, c, 14 * size, col, big ? 0.35f : 0.45f);
                        Glint(p, c, 7 * size, A(col, 0.85f));
                        Disc(p, c, 1.6f * size, A(Color.Lerp(col, Color.white, 0.6f), 0.95f));
                    }
            }
        }
    }
}

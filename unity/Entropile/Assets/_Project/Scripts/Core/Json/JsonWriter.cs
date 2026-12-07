using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Entropile.Core.Json
{
    /// <summary>
    /// Writes the object model of <see cref="JsonReader"/> (JsonObject, lists, doubles, ints, bools,
    /// strings, null). Doubles use round-trip format in the invariant culture, so a save reloads
    /// bit for bit on any device locale.
    /// </summary>
    public static class JsonWriter
    {
        public static string Write(object value, bool indent = false)
        {
            var sb = new StringBuilder();
            Val(sb, value, indent, 0);
            return sb.ToString();
        }

        static void Val(StringBuilder sb, object v, bool ind, int depth)
        {
            switch (v)
            {
                case null: sb.Append("null"); break;
                case bool b: sb.Append(b ? "true" : "false"); break;
                case string s: Str(sb, s); break;
                case double d: Num(sb, d); break;
                case float f: Num(sb, f); break;
                case int i: sb.Append(i.ToString(CultureInfo.InvariantCulture)); break;
                case long l: sb.Append(l.ToString(CultureInfo.InvariantCulture)); break;
                case JsonObject o:
                    sb.Append('{');
                    for (int k = 0; k < o.Keys.Count; k++)
                    {
                        if (k > 0) sb.Append(',');
                        Nl(sb, ind, depth + 1);
                        Str(sb, o.Keys[k]);
                        sb.Append(ind ? ": " : ":");
                        Val(sb, o[o.Keys[k]], ind, depth + 1);
                    }
                    if (o.Count > 0) Nl(sb, ind, depth);
                    sb.Append('}');
                    break;
                case IEnumerable list:
                    sb.Append('[');
                    bool first = true;
                    foreach (var x in list)
                    {
                        if (!first) sb.Append(',');
                        first = false;
                        Val(sb, x, false, depth + 1);
                    }
                    sb.Append(']');
                    break;
                default: throw new ArgumentException($"cannot write {v.GetType()} as JSON");
            }
        }

        static void Num(StringBuilder sb, double d)
        {
            if (double.IsNaN(d)) sb.Append("NaN");
            else if (double.IsPositiveInfinity(d)) sb.Append("Infinity");
            else if (double.IsNegativeInfinity(d)) sb.Append("-Infinity");
            else sb.Append(d.ToString("R", CultureInfo.InvariantCulture));
        }

        static void Str(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        static void Nl(StringBuilder sb, bool ind, int depth)
        {
            if (!ind) return;
            sb.Append('\n').Append(' ', depth * 2);
        }
    }
}

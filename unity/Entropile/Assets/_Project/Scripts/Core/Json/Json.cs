using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Entropile.Core.Json
{
    /// <summary>A JSON object that keeps its key order (balance.json's unlock table is ordered).</summary>
    public sealed class JsonObject
    {
        readonly List<string> _keys = new List<string>();
        readonly Dictionary<string, object> _values = new Dictionary<string, object>();

        public IReadOnlyList<string> Keys => _keys;
        public int Count => _keys.Count;
        public bool Has(string key) => _values.ContainsKey(key);

        public object this[string key]
        {
            get => _values.TryGetValue(key, out var v) ? v : throw new KeyNotFoundException($"JSON key '{key}' missing");
            set { if (!_values.ContainsKey(key)) _keys.Add(key); _values[key] = value; }
        }

        public double Num(string key) => Convert.ToDouble(this[key], CultureInfo.InvariantCulture);
        public double Num(string key, double fallback) => Has(key) && this[key] != null ? Num(key) : fallback;
        public int Int(string key) => checked((int)Num(key));
        public bool Bool(string key, bool fallback = false) => Has(key) && this[key] != null ? (bool)this[key] : fallback;
        public string Str(string key) => (string)this[key];
        public JsonObject Obj(string key) => (JsonObject)this[key];
        public List<object> Arr(string key) => (List<object>)this[key];

        public JsonObject Clone()
        {
            var o = new JsonObject();
            foreach (var k in _keys) o[k] = _values[k] is JsonObject j ? j.Clone() : _values[k];
            return o;
        }
    }

    /// <summary>
    /// Minimal JSON reader with no dependencies, so Entropile.Core loads balance.json the same way
    /// in Unity (IL2CPP) and in .NET. Numbers are doubles (round-trip exact), objects are
    /// <see cref="JsonObject"/>, arrays are <c>List&lt;object&gt;</c>.
    /// </summary>
    public static class JsonReader
    {
        public static object Parse(string text)
        {
            int i = 0;
            var v = Value(text, ref i);
            Ws(text, ref i);
            if (i != text.Length) throw Err(text, i, "trailing characters");
            return v;
        }

        public static JsonObject ParseObject(string text) => (JsonObject)Parse(text);

        static object Value(string s, ref int i)
        {
            Ws(s, ref i);
            if (i >= s.Length) throw Err(s, i, "unexpected end");
            char c = s[i];
            if (c == '{') return Obj(s, ref i);
            if (c == '[') return Arr(s, ref i);
            if (c == '"') return Str(s, ref i);
            if (Lit(s, ref i, "true")) return true;
            if (Lit(s, ref i, "false")) return false;
            if (Lit(s, ref i, "null")) return null;
            if (Lit(s, ref i, "Infinity")) return double.PositiveInfinity;
            if (Lit(s, ref i, "-Infinity")) return double.NegativeInfinity;
            if (Lit(s, ref i, "NaN")) return double.NaN;
            return Number(s, ref i);
        }

        static JsonObject Obj(string s, ref int i)
        {
            var o = new JsonObject();
            i++;
            Ws(s, ref i);
            if (s[i] == '}') { i++; return o; }
            while (true)
            {
                Ws(s, ref i);
                var key = Str(s, ref i);
                Ws(s, ref i);
                if (s[i] != ':') throw Err(s, i, "expected ':'");
                i++;
                o[key] = Value(s, ref i);
                Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; return o; }
                throw Err(s, i, "expected ',' or '}'");
            }
        }

        static List<object> Arr(string s, ref int i)
        {
            var a = new List<object>();
            i++;
            Ws(s, ref i);
            if (s[i] == ']') { i++; return a; }
            while (true)
            {
                a.Add(Value(s, ref i));
                Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; return a; }
                throw Err(s, i, "expected ',' or ']'");
            }
        }

        static string Str(string s, ref int i)
        {
            if (s[i] != '"') throw Err(s, i, "expected string");
            i++;
            var sb = new StringBuilder();
            while (s[i] != '"')
            {
                char c = s[i++];
                if (c != '\\') { sb.Append(c); continue; }
                char e = s[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u': sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber)); i += 4; break;
                    default: throw Err(s, i, "bad escape");
                }
            }
            i++;
            return sb.ToString();
        }

        static double Number(string s, ref int i)
        {
            int start = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            if (i == start) throw Err(s, i, "unexpected character");
            return double.Parse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        static bool Lit(string s, ref int i, string lit)
        {
            if (string.CompareOrdinal(s, i, lit, 0, lit.Length) != 0) return false;
            i += lit.Length;
            return true;
        }

        static void Ws(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }

        static FormatException Err(string s, int i, string msg) => new FormatException($"JSON: {msg} at {i}");
    }
}

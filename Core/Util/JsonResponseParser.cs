using System.Globalization;
using System.Text;
using Gs2.Util.LitJson;

namespace Gs2.Core.Util
{
    /// <summary>
    /// サーバーの応答本文を JsonData にする。結果は JsonMapper.ToObject と同じ。
    /// LitJson は 1 文字ごとの状態遷移で遅いので、普通の JSON だけをここで読む。
    /// 少しでも外れる入力（壊れた JSON、コメント、long に収まらない整数など）は LitJson に任せ、
    /// 例外や独自の解釈も LitJson のものになる。
    /// </summary>
    internal static class JsonResponseParser
    {
        private const int MaxDepth = 64;

        internal static JsonData Parse(string text) => TryParse(text, out var data) ? data : JsonMapper.ToObject(text);

        internal static bool TryParse(string text, out JsonData data)
        {
            data = null;
            if (text == null) return false;
            var position = 0;
            SkipWhiteSpace(text, ref position);
            // LitJson treats a bare scalar differently, so leave it to LitJson.
            if (position >= text.Length || (text[position] != '{' && text[position] != '[')) return false;
            if (!TryReadValue(text, ref position, 0, out var value)) return false;
            SkipWhiteSpace(text, ref position);
            if (position != text.Length) return false;
            data = value;
            return true;
        }

        private static bool TryReadValue(string text, ref int position, int depth, out JsonData value)
        {
            value = null;
            if (position >= text.Length || depth > MaxDepth) return false;
            switch (text[position])
            {
                case '{':
                    return TryReadObject(text, ref position, depth, out value);
                case '[':
                    return TryReadArray(text, ref position, depth, out value);
                case '"':
                    if (!TryReadString(text, ref position, out var str)) return false;
                    value = new JsonData(str);
                    return true;
                case 't':
                    if (!TryReadLiteral(text, ref position, "true")) return false;
                    value = new JsonData(true);
                    return true;
                case 'f':
                    if (!TryReadLiteral(text, ref position, "false")) return false;
                    value = new JsonData(false);
                    return true;
                case 'n':
                    return TryReadLiteral(text, ref position, "null");
                default:
                    return TryReadNumber(text, ref position, out value);
            }
        }

        private static bool TryReadObject(string text, ref int position, int depth, out JsonData value)
        {
            value = new JsonData();
            value.SetJsonType(JsonType.Object);
            position++;
            SkipWhiteSpace(text, ref position);
            if (TryReadChar(text, ref position, '}')) return true;
            while (true)
            {
                if (position >= text.Length || text[position] != '"') return false;
                if (!TryReadString(text, ref position, out var key)) return false;
                SkipWhiteSpace(text, ref position);
                if (!TryReadChar(text, ref position, ':')) return false;
                SkipWhiteSpace(text, ref position);
                if (!TryReadValue(text, ref position, depth + 1, out var item)) return false;
                value[key] = item;
                SkipWhiteSpace(text, ref position);
                if (TryReadChar(text, ref position, '}')) return true;
                if (!TryReadChar(text, ref position, ',')) return false;
                SkipWhiteSpace(text, ref position);
            }
        }

        private static bool TryReadArray(string text, ref int position, int depth, out JsonData value)
        {
            value = new JsonData();
            value.SetJsonType(JsonType.Array);
            position++;
            SkipWhiteSpace(text, ref position);
            if (TryReadChar(text, ref position, ']')) return true;
            while (true)
            {
                if (!TryReadValue(text, ref position, depth + 1, out var item)) return false;
                value.Add(item);
                SkipWhiteSpace(text, ref position);
                if (TryReadChar(text, ref position, ']')) return true;
                if (!TryReadChar(text, ref position, ',')) return false;
                SkipWhiteSpace(text, ref position);
            }
        }

        private static bool TryReadString(string text, ref int position, out string value)
        {
            value = null;
            var start = ++position;
            StringBuilder builder = null;
            while (position < text.Length)
            {
                var c = text[position];
                if (c == '"')
                {
                    value = builder == null
                        ? text.Substring(start, position - start)
                        : builder.Append(text, start, position - start).ToString();
                    position++;
                    return true;
                }
                if (c < ' ') return false;
                if (c != '\\')
                {
                    position++;
                    continue;
                }
                builder = (builder ?? new StringBuilder()).Append(text, start, position - start);
                if (!TryReadEscape(text, ref position, out var escaped)) return false;
                builder.Append(escaped);
                start = position;
            }
            return false;
        }

        private static bool TryReadEscape(string text, ref int position, out char value)
        {
            value = default;
            if (position + 1 >= text.Length) return false;
            var c = text[position + 1];
            position += 2;
            switch (c)
            {
                case '"':
                case '\\':
                case '/':
                    value = c;
                    return true;
                case 'b':
                    value = '\b';
                    return true;
                case 'f':
                    value = '\f';
                    return true;
                case 'n':
                    value = '\n';
                    return true;
                case 'r':
                    value = '\r';
                    return true;
                case 't':
                    value = '\t';
                    return true;
                case 'u':
                    if (position + 4 > text.Length) return false;
                    var code = 0;
                    for (var i = 0; i < 4; i++)
                    {
                        var digit = HexValue(text[position++]);
                        if (digit < 0) return false;
                        code = code * 16 + digit;
                    }
                    value = (char)code;
                    return true;
                default:
                    return false;
            }
        }

        private static int HexValue(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            if (c >= 'A' && c <= 'F') return c - 'A' + 10;
            return -1;
        }

        private static bool TryReadNumber(string text, ref int position, out JsonData value)
        {
            value = null;
            var start = position;
            var negative = TryReadChar(text, ref position, '-');
            var digits = position;
            var integer = 0L;
            while (position < text.Length && IsDigit(text[position]))
            {
                // Overflow is harmless: numbers this long are left to LitJson below.
                integer = unchecked(integer * 10 + (text[position++] - '0'));
            }
            var count = position - digits;
            if (count == 0 || (count > 1 && text[digits] == '0')) return false;

            var isDouble = false;
            if (TryReadChar(text, ref position, '.'))
            {
                isDouble = true;
                if (!SkipDigits(text, ref position)) return false;
            }
            if (position < text.Length && (text[position] == 'e' || text[position] == 'E'))
            {
                isDouble = true;
                position++;
                if (position < text.Length && (text[position] == '+' || text[position] == '-')) position++;
                if (!SkipDigits(text, ref position)) return false;
            }
            if (isDouble)
            {
                if (!double.TryParse(
                    text.Substring(start, position - start),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var number
                )) return false;
                value = new JsonData(number);
                return true;
            }

            // 18 digits always fit in a long.
            if (count > 18) return false;
            if (negative) integer = -integer;
            value = integer >= int.MinValue && integer <= int.MaxValue
                ? new JsonData((int)integer)
                : new JsonData(integer);
            return true;
        }

        private static bool SkipDigits(string text, ref int position)
        {
            var start = position;
            while (position < text.Length && IsDigit(text[position])) position++;
            return position != start;
        }

        private static bool IsDigit(char c) => c >= '0' && c <= '9';

        private static bool TryReadLiteral(string text, ref int position, string literal)
        {
            if (string.CompareOrdinal(text, position, literal, 0, literal.Length) != 0) return false;
            position += literal.Length;
            return true;
        }

        private static bool TryReadChar(string text, ref int position, char expected)
        {
            if (position >= text.Length || text[position] != expected) return false;
            position++;
            return true;
        }

        private static void SkipWhiteSpace(string text, ref int position)
        {
            while (position < text.Length)
            {
                var c = text[position];
                if (c != ' ' && c != '\n' && c != '\r' && c != '\t') return;
                position++;
            }
        }
    }
}

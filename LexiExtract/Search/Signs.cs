using System.Text;

namespace LexiExtract
{
    /// <summary>
    /// The codes that are no letters of their own: accents, vowel signs, tone marks and invisible joiners.
    /// Each kind is written as it stands between the brackets of a regular expression.
    /// </summary>
    internal static class Signs
    {
        private const int End = 0x3100;

        /// <summary>Accents, points and nuktas, which a search may leave out.</summary>
        internal static readonly string Accents;

        /// <summary>All that belongs to the letter before it.</summary>
        internal static readonly string All;

        /// <summary>Invisible joiners, and the vowel points and the stretching line of Arabic script. Writers add and drop them freely.</summary>
        internal const string Ignored = "\u200c\u200d\u0640\u064b-\u0652\u0670";

        private static readonly bool[] _accents = new bool[End], _all = new bool[End], _ignored = new bool[End];

        static Signs()
        {
            for (int i = 0; i < UnicodeData.Marks.Length; i += 2)
            {
                for (char mark = UnicodeData.Marks[i]; mark <= UnicodeData.Marks[i + 1]; mark++)
                {
                    _accents[mark] = IsAccentCode(mark);
                    _all[mark] = mark is not ('\u102b' or '\u102c' or '\u1038'); // Three Myanmar vowel signs stand on their own.
                }
            }

            _ignored['\u200c'] = _ignored['\u200d'] = _ignored['\u0640'] = _ignored['\u0670'] = true;
            Array.Fill(_ignored, true, 0x064b, 8);
            for (int i = 0; i < End; i++)
                _all[i] |= _ignored[i];
            _all['\u0e33'] = _all['\u0eb3'] = true;

            Accents = ToClass(_accents);
            All = ToClass(_all);
        }

        internal static bool IsAccent(char c) => c < End && _accents[c];

        internal static bool IsSign(char c) => c < End && _all[c];

        /// <summary>
        /// Tells accents, points and nuktas from the vowel signs and tone marks that writers never leave out.
        /// </summary>
        internal static bool IsAccentCode(int mark)
        {
            int order = Unicode.GetClass(mark);
            return mark != 0x1037 && (order is 1 or 7 or >= 10 and <= 36 or >= 200);
        }

        internal static string RemoveIgnored(string text)
        {
            StringBuilder? result = null;
            int copied = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= End || !_ignored[text[i]])
                    continue;
                result ??= new StringBuilder(text.Length);
                result.Append(text, copied, i - copied);
                copied = i + 1;
            }
            return result == null ? text : result.Append(text, copied, text.Length - copied).ToString();
        }

        private static string ToClass(bool[] signs)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < End; i++)
            {
                if (!signs[i])
                    continue;
                int last = i;
                while (last + 1 < End && signs[last + 1])
                    last++;
                result.Append((char)i).Append('-').Append((char)last);
                i = last;
            }
            return result.ToString();
        }
    }
}

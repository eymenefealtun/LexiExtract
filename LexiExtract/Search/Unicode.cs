using System.Text;

namespace LexiExtract
{
    /// <summary>
    /// Takes letters apart and puts them together again, as the NFD and NFC forms of Unicode do.
    /// string.Normalize() does nothing where .NET runs without its language data, as in the small Docker images.
    /// </summary>
    internal static class Unicode
    {
        // Korean syllables are not in the tables, because their codes can be calculated.
        private const int FirstSyllable = 0xAC00, FirstLead = 0x1100, FirstVowel = 0x1161, FirstTail = 0x11A7;
        private const int Leads = 19, Vowels = 21, Tails = 28;

        private static readonly Dictionary<int, int[]> _parts = new Dictionary<int, int[]>();
        private static readonly Dictionary<(int, int), int> _joined = new Dictionary<(int, int), int>();
        private static readonly Dictionary<int, int> _classes = new Dictionary<int, int>();

        // What a char does in a text: 0 starts a letter and stays as it is, 255 may change or join the letter before it,
        // and anything else is the class of a mark, which only has to stand after the marks of a lower class.
        private const byte Changes = 255;
        private static readonly byte[] _kinds = new byte[0x10000];

        static Unicode()
        {
            for (int i = 0; i < UnicodeData.Classes.Length; i += 3)
            {
                for (int mark = UnicodeData.Classes[i]; mark <= UnicodeData.Classes[i + 1]; mark++)
                {
                    _classes[mark] = UnicodeData.Classes[i + 2];
                    if (mark < _kinds.Length)
                        _kinds[mark] = (byte)UnicodeData.Classes[i + 2];
                }
            }

            foreach (string text in UnicodeData.Composed)
            {
                int[] letters = ToCodes(text);
                SetChanges(letters[0]);
                for (int i = 1; i < letters.Length; i += 2)
                {
                    _parts[letters[i + 1]] = new[] { letters[i], letters[0] };
                    _joined[(letters[i], letters[0])] = letters[i + 1];
                }
            }

            foreach ((int first, string text) in UnicodeData.Replaced)
            {
                int[] letters = ToCodes(text);
                for (int i = 0; i < letters.Length; i++)
                {
                    _parts[first + i] = new[] { letters[i] };
                    SetChanges(first + i);
                }
            }

            foreach (string text in UnicodeData.Split)
            {
                int[] letters = ToCodes(text);
                _parts[letters[0]] = letters.Skip(1).ToArray();
                SetChanges(letters[0]);
            }

            Array.Fill(_kinds, Changes, FirstVowel, Vowels);
            Array.Fill(_kinds, Changes, FirstTail + 1, Tails - 1);
            Array.Fill(_kinds, Changes, 0xD800, 0x800); // Halves of the letters outside the basic plane, to be on the safe side.
        }

        /// <summary>
        /// Writes every letter with as few codes as possible.
        /// </summary>
        internal static string Compose(string text)
        {
            StringBuilder? result = null;
            List<int> letters = new List<int>();
            int copied = 0;

            for (int i = 0; i < text.Length; i++)
            {
                byte kind = _kinds[text[i]];
                if (kind == 0 || (kind != Changes && (i == 0 || _kinds[text[i - 1]] <= kind)))
                    continue;

                int start = i, end = i + 1;
                while (start > copied && (start == i || _kinds[text[start]] != 0))
                    start--;
                while (end < text.Length && _kinds[text[end]] != 0)
                    end++;

                letters.Clear();
                foreach (Rune letter in text.AsSpan(start, end - start).EnumerateRunes())
                    AddParts(letter.Value, letters);
                Sort(letters);
                Join(letters);

                result ??= new StringBuilder(text.Length);
                result.Append(text, copied, start - copied);
                foreach (int letter in letters)
                    Append(result, letter);
                copied = end;
                i = end - 1;
            }

            return result == null ? text : result.Append(text, copied, text.Length - copied).ToString();
        }

        /// <summary>
        /// Returns the codes of the text, with every mark apart from its letter.
        /// </summary>
        internal static List<int> TakeApart(string text)
        {
            List<int> parts = new List<int>();
            foreach (Rune letter in text.EnumerateRunes())
                AddParts(letter.Value, parts);
            Sort(parts);
            return parts;
        }

        /// <summary>
        /// Returns the combining class: 0 for letters and for signs that stand on their own.
        /// </summary>
        internal static int GetClass(int code)
        {
            return _classes.TryGetValue(code, out int order) ? order : 0;
        }

        private static void AddParts(int letter, List<int> parts)
        {
            int syllable = letter - FirstSyllable;
            if (syllable >= 0 && syllable < Leads * Vowels * Tails)
            {
                parts.Add(FirstLead + syllable / (Vowels * Tails));
                parts.Add(FirstVowel + syllable / Tails % Vowels);
                if (syllable % Tails != 0)
                    parts.Add(FirstTail + syllable % Tails);
            }
            else if (_parts.TryGetValue(letter, out int[]? smaller))
            {
                foreach (int part in smaller)
                    AddParts(part, parts);
            }
            else
            {
                parts.Add(letter);
            }
        }

        // Puts the marks of each letter in order. Marks of the same class stay as they are.
        private static void Sort(List<int> parts)
        {
            for (int i = 1; i < parts.Count; i++)
            {
                int part = parts[i], order = GetClass(part), place = i;
                if (order == 0)
                    continue;
                for (; place > 0 && GetClass(parts[place - 1]) > order; place--)
                    parts[place] = parts[place - 1];
                parts[place] = part;
            }
        }

        private static void Join(List<int> parts)
        {
            int count = 0, letter = -1, lastClass = 0;
            foreach (int part in parts.ToArray())
            {
                int order = GetClass(part);
                // A mark reaches its letter unless one of the same or a higher class stands between them.
                if (letter >= 0 && (letter == count - 1 || lastClass < order) && TryJoin(parts[letter], part, out int joined))
                {
                    parts[letter] = joined;
                    continue;
                }
                if (order == 0)
                    letter = count;
                lastClass = order;
                parts[count++] = part;
            }
            parts.RemoveRange(count, parts.Count - count);
        }

        private static bool TryJoin(int first, int second, out int joined)
        {
            int lead = first - FirstLead, vowel = second - FirstVowel;
            if (lead >= 0 && lead < Leads && vowel >= 0 && vowel < Vowels)
            {
                joined = FirstSyllable + (lead * Vowels + vowel) * Tails;
                return true;
            }

            int syllable = first - FirstSyllable, tail = second - FirstTail;
            if (syllable >= 0 && syllable < Leads * Vowels * Tails && syllable % Tails == 0 && tail > 0 && tail < Tails)
            {
                joined = first + tail;
                return true;
            }

            return _joined.TryGetValue((first, second), out joined);
        }

        private static void Append(StringBuilder result, int code)
        {
            if (code < 0x10000)
                result.Append((char)code);
            else
                result.Append(char.ConvertFromUtf32(code));
        }

        private static int[] ToCodes(string text)
        {
            return text.EnumerateRunes().Select(rune => rune.Value).ToArray();
        }

        private static void SetChanges(int code)
        {
            if (code < _kinds.Length)
                _kinds[code] = Changes;
        }
    }
}

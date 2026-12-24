using System.Text;
using System.Text.RegularExpressions;

namespace LexiExtract
{
    /// <summary>
    /// Compares the letters of one language the way its readers do.
    /// </summary>
    internal sealed class Alphabet
    {
        // Full-width letters and half-width katakana. Not the full-width comma, which would split a word.
        private static readonly Regex _otherWidth = new Regex("[\uff01-\uff0b\uff0d-\uff5e\uff61-\uff9f]+");
        private const string HalfWidthKatakana = "。「」、・ヲァィゥェォャュョッーアイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワン\u3099\u309a";

        /// <summary>
        /// Lower case letters with an accent, by the letter under it.
        /// </summary>
        internal static readonly Dictionary<int, string> Accented = new Dictionary<int, string>();

        private readonly string _language;
        private readonly OrderedPairs _same = new OrderedPairs();
        private readonly List<(string Text, List<int> Parts)> _own;

        /// <summary>
        /// What else is found by typing a letter or a pair of letters, as long as accents are ignored.
        /// </summary>
        internal OrderedPairs AlsoFinds { get; } = new OrderedPairs();

        static Alphabet()
        {
            for (char letter = '\u00c0'; letter < '\u2000'; letter++)
            {
                List<int> parts = TakeApart(letter.ToString());
                if (parts.Count > 1 && HasOnlyAccents(parts) && char.ToLowerInvariant(letter) == letter && letter != 'İ')
                    Accented[parts[0]] = Accented.GetValueOrDefault(parts[0], "") + letter;
            }
        }

        internal Alphabet(string language)
        {
            _language = language;
            AddTo(_same, Letters.Same[""]);
            AddTo(_same, Letters.Same.GetValueOrDefault(language));

            string[] own = Fold(Letters.Own[""] + " " + Letters.Own.GetValueOrDefault(language)).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _own = own.Select(letter => (letter, TakeApart(letter))).ToList();

            foreach (string key in Letters.AlsoFinds[""].Keys)
                if (!own.Contains(key) && !own.Contains(Letters.AlsoFinds[""][key]))
                    AlsoFinds[key] = Letters.AlsoFinds[""][key];
            AddTo(AlsoFinds, Letters.AlsoFinds.GetValueOrDefault(language));
        }

        /// <summary>
        /// Writes the text the way the search compares it: in lower case, with one code for each letter.
        /// </summary>
        internal string Fold(string text)
        {
            if (_language is "Azerbaijani" or "Turkish")
                text = Unicode.Compose(text).Replace('İ', 'i').Replace('I', 'ı');
            // In Unicode the lower case of İ is i and a dot, but .NET leaves the letter as it is.
            text = Unicode.Compose(text.Replace("İ", "i\u0307").ToLowerInvariant()).Replace("\u0307", "");
            if (_language is "Chinese" or "Japanese")
                text = _otherWidth.Replace(text, match => ToUsualWidth(match.Value));
            foreach (string old in _same.Keys)
                text = text.Replace(old, _same[old]);
            return text;
        }

        /// <summary>
        /// Writes what a user has typed like the words of the list, without the codes that make no difference.
        /// </summary>
        internal string FoldTyped(string text)
        {
            // Half of a surrogate pair is no letter, but it would be found inside of one. In UTF-8 it cannot be written.
            text = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(text));
            return Signs.RemoveIgnored(Fold(text));
        }

        /// <summary>
        /// Leaves out the accents, but not the marks that belong to a letter of the language or to a vowel sign.
        /// </summary>
        internal string WithoutAccent(string letter)
        {
            List<int> parts = TakeApart(letter);
            if (!HasOnlyAccents(parts))
                return letter;
            foreach ((string text, List<int> ownParts) in _own)
                if (ownParts[0] == parts[0] && ownParts.Skip(1).All(mark => parts.IndexOf(mark, 1) != -1))
                    return text;
            return char.ConvertFromUtf32(parts[0]);
        }

        /// <summary>
        /// Returns a regular expression for the letter and its accented forms, but not for another letter of the language.
        /// </summary>
        internal string GetForms(char letter)
        {
            IEnumerable<char> accented = Accented.GetValueOrDefault(TakeApart(letter.ToString())[0], "").Where(form => WithoutAccent(form.ToString()) == letter.ToString());
            IEnumerable<string> others = _own.Where(own => own.Text.Length > 1 && own.Text[0] == letter).Select(own => $"(?!{own.Text.Substring(1)})");
            // Regex.Escape does not escape ] and -, which have a meaning between brackets.
            return $"[\\u{(int)letter:x4}{string.Concat(accented)}]{string.Concat(others)}";
        }

        private static List<int> TakeApart(string letter)
        {
            List<int> parts = new List<int>();
            foreach (int part in Unicode.TakeApart(letter))
            {
                if (Letters.Strokes.TryGetValue(part, out (int Letter, int Mark) stroke))
                    parts.AddRange(new[] { stroke.Letter, stroke.Mark });
                else
                    parts.Add(part);
            }
            return parts;
        }

        private static bool HasOnlyAccents(List<int> parts)
        {
            return parts.Skip(1).All(Signs.IsAccentCode);
        }

        private static string ToUsualWidth(string text)
        {
            return Unicode.Compose(string.Concat(text.Select(c => c <= '\uff5e' ? (char)(c - 0xfee0) : HalfWidthKatakana[c - 0xff61])));
        }

        private static void AddTo(OrderedPairs all, OrderedPairs? pairs)
        {
            if (pairs != null)
                foreach (string key in pairs.Keys)
                    all[key] = pairs[key];
        }
    }
}

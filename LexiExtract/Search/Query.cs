using System.Text;
using System.Text.RegularExpressions;

namespace LexiExtract
{
    internal enum AccentRule
    {
        /// <summary>Accents have to be the same.</summary>
        Exact,
        /// <summary>Only the accents that are typed have to be there.</summary>
        Typed,
        /// <summary>Accents make no difference.</summary>
        Ignored,
    }

    /// <summary>
    /// Turns what is typed into regular expressions for words that Alphabet.Fold() has written.
    /// </summary>
    internal sealed class Query
    {
        /// <summary>A letter, a digit or an underscore. In .NET \w has the marks as well.</summary>
        internal const string Letter = @"[\p{L}\p{N}_]";

        internal const string WordStart = ",[" + Signs.Ignored + "]*(?![" + Signs.Ignored + "])";
        internal const string WordEnd = "(?![^,])";

        private readonly Alphabet _alphabet;
        private readonly AccentRule _accents;
        private readonly OrderedPairs _also;
        private readonly Regex _tokens;

        /// <summary>
        /// Whether a letter with an accent has been typed.
        /// </summary>
        internal bool HasAccents { get; private set; }

        internal Query(Alphabet alphabet, AccentRule accents)
        {
            _alphabet = alphabet;
            _accents = accents;
            _also = accents == AccentRule.Exact ? new OrderedPairs() : alphabet.AlsoFinds;
            // The longest first, then any letter: outside the basic plane it is a pair of chars.
            IEnumerable<string> tokens = _also.Keys.OrderByDescending(key => key.Length).Append($"(?:[\ud800-\udbff][\udc00-\udfff]|.)[{Signs.Accents}]*");
            _tokens = new Regex(string.Join("|", tokens), RegexOptions.Singleline);
        }

        internal string GetExpression(string typed)
        {
            StringBuilder result = new StringBuilder();
            foreach (Match match in _tokens.Matches(_alphabet.FoldTyped(typed)))
            {
                if (_also.Contains(match.Value))
                {
                    (string found, string condition) = SplitCondition(_also[match.Value]);
                    result.Append($"(?:{GetLetters(match.Value)}|{GetLetters(found)}{condition})");
                }
                else
                {
                    result.Append(GetLetter(match.Value));
                }
            }
            return result.ToString();
        }

        /// <summary>
        /// Parts a value of Letters.AlsoFinds into the letters and the condition on what follows them.
        /// </summary>
        internal static (string Letters, string Condition) SplitCondition(string found)
        {
            int bracket = found.IndexOf('(');
            return bracket == -1 ? (found, "") : (found.Substring(0, bracket), found.Substring(bracket));
        }

        private string GetLetters(string typed)
        {
            StringBuilder result = new StringBuilder();
            for (int start = 0, end; start < typed.Length; start = end)
            {
                for (end = start + 1; end < typed.Length && Signs.IsAccent(typed[end]);)
                    end++;
                result.Append(GetLetter(typed.Substring(start, end - start)));
            }
            return result.ToString();
        }

        private string GetLetter(string typed)
        {
            string plain = _alphabet.WithoutAccent(typed);
            bool hasAccent = typed != plain;
            HasAccents |= hasAccent;
            if (_accents == AccentRule.Exact || (_accents == AccentRule.Typed && hasAccent))
                return $"{Regex.Escape(typed)}[{Signs.Ignored}]*(?![{Signs.Accents}])";
            return $"{(plain.Length == 1 ? _alphabet.GetForms(plain[0]) : Regex.Escape(plain))}[{Signs.Accents}{Signs.Ignored}]*";
        }
    }
}

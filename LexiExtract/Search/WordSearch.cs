using System.Text;
using System.Text.RegularExpressions;

namespace LexiExtract
{
    /// <summary>
    /// Finds words by their letters, which are compared and counted the way the readers of each language do it.
    /// </summary>
    internal static class WordSearch
    {
        // A letter goes on with signs, and in Indic scripts with consonants that melt into the one before them:
        // "हिन्दी" is six codes but two letters.
        private const string Viramas = "\u094d\u09cd\u0a4d\u0acd\u0b4d\u0c4d\u0ccd\u0d4d\u0d4e\u1039\u17d2";
        private static readonly string _inside = GetInside();

        // One letter that is not a comma, and the same for texts that have letters outside the basic plane: these are pairs of chars.
        private const string AnyCode = "[^,]";
        private const string AnyCodeOrPair = "(?:[^,\ud800-\udfff]|[\ud800-\udbff][\udc00-\udfff])";

        internal static string[] Search(byte[] list, string language, string? startsWith, string? endsWith, string? contains, string? pattern,
            int? length, int? minLength, int? maxLength, bool ignoreAccents)
        {
            int lowest = Math.Max(1, Math.Max(length ?? 1, minLength ?? 1));
            int highest = Math.Min(length ?? int.MaxValue, maxLength ?? int.MaxValue);
            if ($"{startsWith}{endsWith}{contains}{pattern}".Contains(',') || highest < lowest)
                return Array.Empty<string>();

            string GetExpression(Query query, bool hasSigns, bool hasPairs)
            {
                string any = hasPairs ? AnyCodeOrPair : AnyCode;
                // The letter takes all of its signs, and nothing makes it give some back.
                string anyLetter = hasSigns ? $"(?:{any}(?>{_inside}*))" : any;
                StringBuilder result = new StringBuilder(Query.WordStart);

                if (!string.IsNullOrEmpty(startsWith))
                    result.Append($"(?={query.GetExpression(startsWith)})");
                if (lowest > 1 || highest < int.MaxValue)
                    result.Append($"(?={anyLetter}{{{lowest},{(highest < int.MaxValue ? highest : "")}}}{Query.WordEnd})");
                if (!string.IsNullOrEmpty(pattern))
                {
                    result.Append("(?=");
                    string[] parts = pattern.Split('.');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        // ".ी" stands for a letter with this vowel sign, and only here the dot may leave a sign over.
                        if (i > 0)
                            result.Append(parts[i].Length > 0 && Signs.IsSign(parts[i][0]) ? $"{any}{_inside}*" : anyLetter);
                        if (parts[i].Length > 0)
                            result.Append(query.GetExpression(parts[i])).Append(hasSigns ? $"(?!{_inside})" : "");
                    }
                    result.Append(Query.WordEnd + ")");
                }
                if (!string.IsNullOrEmpty(endsWith))
                    result.Append($"(?=[^,]*{query.GetExpression(endsWith)}{Query.WordEnd})");
                if (!string.IsNullOrEmpty(contains))
                    result.Append($"(?=[^,]*?{query.GetExpression(contains)})");
                return result.ToString();
            }

            Alphabet alphabet = new Alphabet(language);
            List<string> found = new List<string>();
            // A typed accent has to be there. Only when no word fits it is ignored too: the Spanish list has no accents at all.
            foreach (AccentRule accents in ignoreAccents ? new[] { AccentRule.Typed, AccentRule.Ignored } : new[] { AccentRule.Exact })
            {
                Query query = new Query(alphabet, accents);
                Find(list, alphabet, (hasSigns, hasPairs) => GetExpression(query, hasSigns, hasPairs), found);
                if (found.Count > 0 || !query.HasAccents)
                    break;
            }
            return found.ToArray();
        }

        /// <summary>
        /// Adds the words that fit. The expression for text without any signs is simpler and faster.
        /// </summary>
        private static void Find(byte[] list, Alphabet alphabet, Func<bool, bool, string> getExpression, List<string> found)
        {
            Dictionary<(bool, bool), Regex> expressions = new Dictionary<(bool, bool), Regex>();
            foreach (string chunk in WordList.Chunks(list))
            {
                string folded = "," + alphabet.Fold(chunk);
                bool hasSigns = false, hasPairs = false;
                foreach (char c in folded)
                {
                    hasSigns |= Signs.IsSign(c);
                    hasPairs |= char.IsSurrogate(c);
                }
                if (!expressions.TryGetValue((hasSigns, hasPairs), out Regex? expression))
                {
                    expression = new Regex(getExpression(hasSigns, hasPairs), RegexOptions.Compiled);
                    expressions.Add((hasSigns, hasPairs), expression);
                }

                // The words of the chunk are in the same order as the folded ones, so counting the commas leads from one to the other.
                int position = 0, word = 0;
                for (Match match = expression.Match(folded); match.Success; match = match.NextMatch())
                {
                    for (int comma; (comma = folded.IndexOf(',', position, match.Index - position)) != -1; position = comma + 1)
                        word = chunk.IndexOf(',', word) + 1;
                    position = match.Index;
                    int end = chunk.IndexOf(',', word);
                    found.Add(end == -1 ? chunk.Substring(word) : chunk.Substring(word, end - word));
                }
            }
        }

        private static string GetInside()
        {
            StringBuilder vowels = new StringBuilder();
            for (int block = 0x900; block < 0xd80; block += 0x80)
                vowels.Append((char)(block + 4)).Append('-').Append((char)(block + 20)).Append((char)(block + 0x50)).Append((char)(block + 0x60)).Append((char)(block + 0x61));
            string consonant = $"(?![{vowels}\u0972-\u0977\u0d7a-\u0d7f]){Query.Letter}";

            string joined =
                $"(?<=[{Viramas}\u0bcd\u200d])(?:" + // only for speed: it rules out most consonants at once
                $"(?:(?<=[{Viramas}])|(?<=[{Viramas}]\u200d)|(?<=\u0dca\u200d)){consonant}" +
                "|(?<=\u0b95\u0bcd)\u0bb7|(?<=\u0bb8\u0bcd)\u0bb0(?=\u0bc0))"; // Tamil has only two: க்ஷ and ஸ்ரீ
            return $"(?:[{Signs.All}]|{joined})";
        }
    }
}

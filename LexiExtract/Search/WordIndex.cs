using System.Text;
using System.Text.RegularExpressions;

namespace LexiExtract
{
    /// <summary>
    /// Tells at once whether a list has a word.
    /// A set of the words would take several times as much memory as the list. Here they are put into boxes, each a text of its own,
    /// and the letters of a word without their accents say which box it is in.
    /// </summary>
    internal sealed class WordIndex
    {
        private const int BoxSize = 1024;

        private readonly Alphabet _alphabet;
        private readonly Query _query;
        private readonly string?[] _plain = new string?[0x2000]; // Accented letters without their accents.
        private readonly byte[][] _boxes; // In UTF-8, with a comma before and after each word.

        internal WordIndex(byte[] list, string language)
        {
            _alphabet = new Alphabet(language);
            _query = new Query(_alphabet, AccentRule.Ignored);
            foreach (char letter in string.Concat(Alphabet.Accented.Values))
            {
                string plain = _alphabet.WithoutAccent(letter.ToString());
                if (plain != letter.ToString())
                    _plain[letter] = plain;
            }

            _boxes = new byte[WordList.GetLength(list) / BoxSize + 1][];
            int[] lengths = new int[_boxes.Length];
            foreach (string chunk in WordList.Chunks(list))
            {
                string words = Signs.RemoveIgnored(_alphabet.Fold(chunk));
                string plainWords = RemoveAccents(words);
                for (int start = 0, plainStart = 0; start <= words.Length;)
                {
                    int end = GetEnd(words, start), plainEnd = GetEnd(plainWords, plainStart);
                    int box = GetBox(plainWords.AsSpan(plainStart, plainEnd - plainStart));
                    Add(ref _boxes[box], ref lengths[box], words.AsSpan(start, end - start));
                    start = end + 1;
                    plainStart = plainEnd + 1;
                }
            }
            for (int i = 0; i < _boxes.Length; i++)
                Array.Resize(ref _boxes[i], lengths[i]);
        }

        internal bool Has(string word, bool ignoreAccents)
        {
            word = _alphabet.FoldTyped(word);
            if (word.Length == 0 || word.Contains(','))
                return false;
            string plain = RemoveAccents(word);
            byte[] box = _boxes[GetBox(plain)];
            if (box.AsSpan().IndexOf(Encoding.UTF8.GetBytes($",{word},")) != -1)
                return true;
            if (!ignoreAccents)
                return false;
            string words = Encoding.UTF8.GetString(box);
            return RemoveAccents(words).Contains($",{plain},") && Regex.IsMatch(words, $",{_query.GetExpression(word)}{Query.WordEnd}");
        }

        /// <summary>
        /// Writes words that fit each other in the same way, once accents are ignored.
        /// </summary>
        private string RemoveAccents(string words)
        {
            Dictionary<string, string> letters = new Dictionary<string, string>();
            StringBuilder? result = null;
            int copied = 0;
            for (int start = 0, end; start < words.Length; start = end)
            {
                end = start + (char.IsHighSurrogate(words[start]) && start + 1 < words.Length ? 2 : 1);
                string? plain = words[start] < _plain.Length ? _plain[words[start]] : null;
                if (end < words.Length && Signs.IsAccent(words[end]))
                {
                    while (end < words.Length && Signs.IsAccent(words[end]))
                        end++;
                    string letter = words.Substring(start, end - start);
                    if (!letters.TryGetValue(letter, out plain))
                        letters[letter] = plain = _alphabet.WithoutAccent(letter);
                }
                if (plain == null)
                    continue;
                result ??= new StringBuilder(words.Length);
                result.Append(words, copied, start - copied).Append(plain);
                copied = end;
            }
            if (result != null)
                words = result.Append(words, copied, words.Length - copied).ToString();

            foreach (string typed in _alphabet.AlsoFinds.Keys)
                words = words.Replace(Query.SplitCondition(_alphabet.AlsoFinds[typed]).Letters, typed);
            return words;
        }

        private int GetBox(ReadOnlySpan<char> plainWord)
        {
            uint hash = 2166136261;
            foreach (char c in plainWord)
                hash = (hash ^ c) * 16777619;
            return (int)((hash ^ hash >> 15) % (uint)_boxes.Length);
        }

        private static void Add(ref byte[] box, ref int length, ReadOnlySpan<char> word)
        {
            int size = Encoding.UTF8.GetByteCount(word) + 1;
            if (box == null)
            {
                box = new byte[BoxSize];
                box[length++] = (byte)',';
            }
            if (length + size > box.Length)
                Array.Resize(ref box, Math.Max(box.Length * 2, length + size));
            length += Encoding.UTF8.GetBytes(word, box.AsSpan(length));
            box[length++] = (byte)',';
        }

        private static int GetEnd(string words, int start)
        {
            int end = words.IndexOf(',', start);
            return end == -1 ? words.Length : end;
        }
    }
}

using System.Text.RegularExpressions;

namespace LexiExtract
{
    public static class LexiExtractor
    {
        // Every language by its name and its codes.
        private static readonly Lazy<Dictionary<string, Type>> _languages = new Lazy<Dictionary<string, Type>>(() =>
        {
            Dictionary<string, Type> languages = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
            foreach (Type type in typeof(Language).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Language))))
            {
                languages[type.Name] = type;
                foreach (string code in Create(type).Codes)
                    languages[code] = type;
            }
            return languages;
        });

        /// <summary>
        /// Returns random words from the source array.
        /// </summary>
        /// <returns>
        /// a string array.
        /// </returns>
        /// <param name="source">The words to draw from.</param>
        /// <param name="numberOfWords">How many words to draw. The same word can come up more than once.</param>
        /// <returns></returns>
        public static string[] GetRandomWords(this string[] source, int numberOfWords)
        {
            string[] resultArray = new string[numberOfWords];

            for (int i = 0; i < numberOfWords; i++)
                resultArray[i] = source[Random.Shared.Next(source.Length)];

            return resultArray;
        }

        /// <summary>
        /// Return one random word from the source array.
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static string GetRandomWord(this string[] source)
        {
            return source[Random.Shared.Next(source.Length)];
        }

        /// <summary>
        /// Saves every list that is downloaded from now on, so that the next start of the program does not download it.
        /// Call this once, at the start of the program.
        /// A saved list is downloaded again when it has changed on GitHub. When GitHub cannot be reached, it is used as it is.
        /// If a list cannot be saved, there is a warning in <see cref="System.Diagnostics.Trace"/> and everything else works as usual.
        /// </summary>
        /// <param name="folder">Where to save the lists. If it is left out, they are saved in ~/.cache/lexiextract.</param>
        public static void UseCache(string? folder = null)
        {
            Cache.Use(folder);
        }

        /// <summary>
        /// Returns all the available language classes, each language once (old, misspelled names are left out).
        /// </summary>
        public static List<Language> GetLanguages()
        {
            return typeof(Language).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Language)) && !t.IsDefined(typeof(ObsoleteAttribute), false)).Select(Create).ToList();
        }

        /// <summary>
        /// Returns the names of all languages by their codes of ISO 639: "af" is "Afrikaans", "am" is "Amharic" and so on.
        /// </summary>
        public static Dictionary<string, string> GetLanguageCodes()
        {
            return GetLanguages().ToDictionary(language => language.Codes[0], language => language.Folder);
        }

        /// <summary>
        /// Returns the language class from its name or its code of ISO 639, or null if there is no such language.
        /// "Turkish", "tr" and "tur" are the same. Capital letters and spaces do not matter, nor does a country or a script after the code, as in "tr-TR".
        /// </summary>
        /// <param name="languageName">The English name or the code of the language.</param>
        public static Language GetLanguage(string languageName)
        {
            string name = Regex.Replace(languageName, @"\s|[-_.@].*", "");
            return _languages.Value.TryGetValue(name, out Type? type) ? Create(type) : null!;
        }

        private static Language Create(Type type)
        {
            return (Language)Activator.CreateInstance(type)!;
        }
    }
}

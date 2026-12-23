namespace LexiExtract
{
    public static class LexiExtractor
    {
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
        /// Return all the available language classes, each language once (old, misspelled names are left out).
        /// </summary>
        /// <returns></returns>
        public static List<Language> GetLanguages()
        {
            return typeof(Language).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Language)) && !t.IsDefined(typeof(ObsoleteAttribute), false)).Select(t => (Language)Activator.CreateInstance(t)).ToList();
        }

        /// <summary>
        /// Return the language class from its name, or null if there is no such language.
        /// Capital letters and spaces do not matter: "Haitian Creole" and "haitiancreole" are the same.
        /// </summary>
        /// <returns></returns>
        public static Language GetLanguage(string languageName)
        {
            string className = languageName.Replace(" ", "");
            return typeof(Language).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Language)) && t.Name.Equals(className, StringComparison.OrdinalIgnoreCase)).Select(t => (Language)Activator.CreateInstance(t)).FirstOrDefault();
        }

    }
}

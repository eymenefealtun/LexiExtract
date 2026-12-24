namespace LexiExtract
{
    /// <summary>
    /// What every language can do.
    /// </summary>
    public abstract class Language
    {
        /// <summary>The name of the list in the data repository.</summary>
        internal virtual string Folder => GetType().Name;

        /// <summary>
        /// Returns all the words of the language.
        /// </summary>
        public virtual string[] GetAllWords()
        {
            return Helpers.ExtractArray(Helpers.GetMainUrl(Folder));
        }

        /// <summary>
        /// Returns all the words of the language, without keeping the caller waiting.
        /// </summary>
        public virtual Task<string[]> GetAllWordsAsync()
        {
            return Helpers.ExtractArrayAsync(Helpers.GetMainUrl(Folder));
        }
    }
}

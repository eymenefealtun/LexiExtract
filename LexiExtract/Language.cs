namespace LexiExtract
{
    /// <summary>
    /// What every language can do.
    /// </summary>
    public abstract class Language
    {
        /// <summary>The name of the list in the data repository.</summary>
        internal virtual string Folder => GetType().Name;

        /// <summary>The codes of ISO 639: the usual one first, then the others that mean the same language.</summary>
        internal virtual string[] Codes => Array.Empty<string>();

        /// <summary>
        /// Returns all the words of the language.
        /// </summary>
        public virtual string[] GetAllWords()
        {
            return WordList.Split(Helpers.Download(Folder));
        }

        /// <summary>
        /// Returns all the words of the language, without keeping the caller waiting.
        /// </summary>
        public virtual Task<string[]> GetAllWordsAsync()
        {
            return Task.Run(async () => WordList.Split(await Helpers.DownloadAsync(Folder).ConfigureAwait(false)));
        }
    }
}

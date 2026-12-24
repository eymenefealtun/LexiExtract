namespace LexiExtract
{
    /// <summary>
    /// What every language can do. Keep the object when you search: it downloads its list only once.
    /// </summary>
    public abstract class Language
    {
        // Lets one caller at a time download the list, so that the others wait for it instead of downloading it again.
        // Waiting cannot freeze a window for good: the one who has the gate never needs the thread of the window.
        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private volatile byte[]? _list;

        /// <summary>The name of the list in the data repository.</summary>
        internal virtual string Folder => GetType().Name;

        /// <summary>The codes of ISO 639: the usual one first, then the others that mean the same language.</summary>
        internal virtual string[] Codes => Array.Empty<string>();

        /// <summary>
        /// Returns all the words of the language.
        /// </summary>
        public virtual string[] GetAllWords()
        {
            return WordList.Split(_list ?? Helpers.Download(Folder));
        }

        /// <summary>
        /// Returns all the words of the language, without keeping the caller waiting.
        /// </summary>
        public virtual Task<string[]> GetAllWordsAsync()
        {
            return Task.Run(async () => WordList.Split(_list ?? await Helpers.DownloadAsync(Folder).ConfigureAwait(false)));
        }

        /// <summary>
        /// Returns the words that fit everything that is given, for example <c>Search(startsWith: "ka", length: 5)</c>.
        /// Capital letters make no difference. The first search downloads the list and keeps it for the next ones.
        /// </summary>
        /// <param name="startsWith">The beginning of the word.</param>
        /// <param name="endsWith">The end of the word.</param>
        /// <param name="contains">Letters anywhere in the word.</param>
        /// <param name="pattern">The whole word, with a dot for every letter that may be anything: "k.t.p" finds "kitap" and "kutup".</param>
        /// <param name="length">The number of letters, counted as they are read: a vowel sign belongs to its letter, so "हिन्दी" has two.</param>
        /// <param name="minLength">The smallest number of letters.</param>
        /// <param name="maxLength">The largest number of letters.</param>
        /// <param name="ignoreAccents">
        /// If true, "a" also finds "â", but "o" does not find "ö" where that is a letter of its own, as in Turkish.
        /// An accent that is typed has to be there, unless no word fits. If false, accents always have to be the same.
        /// </param>
        public string[] Search(string? startsWith = null, string? endsWith = null, string? contains = null, string? pattern = null,
            int? length = null, int? minLength = null, int? maxLength = null, bool ignoreAccents = true)
        {
            return WordSearch.Search(GetList(), GetType().Name, startsWith, endsWith, contains, pattern, length, minLength, maxLength, ignoreAccents);
        }

        /// <summary>
        /// Does the same as <see cref="Search"/>, without keeping the caller waiting.
        /// </summary>
        /// <inheritdoc cref="Search" path="/param"/>
        public Task<string[]> SearchAsync(string? startsWith = null, string? endsWith = null, string? contains = null, string? pattern = null,
            int? length = null, int? minLength = null, int? maxLength = null, bool ignoreAccents = true)
        {
            // Not only the download runs in the background: searching a long list takes seconds.
            return Task.Run(async () => WordSearch.Search(await GetListAsync().ConfigureAwait(false), GetType().Name,
                startsWith, endsWith, contains, pattern, length, minLength, maxLength, ignoreAccents));
        }

        private byte[] GetList()
        {
            if (_list is byte[] list)
                return list;

            _gate.Wait();
            try
            {
                return _list ??= Helpers.Download(Folder);
            }
            finally
            {
                _gate.Release();
            }
        }

        private async Task<byte[]> GetListAsync()
        {
            if (_list is byte[] list)
                return list;

            await _gate.WaitAsync().ConfigureAwait(false);
            try
            {
                return _list ??= await Helpers.DownloadAsync(Folder).ConfigureAwait(false);
            }
            finally
            {
                _gate.Release();
            }
        }
    }
}

namespace LexiExtract
{
    /// <summary>
    /// What every language can do. Keep the object when you search or check words: it downloads its list only once.
    /// </summary>
    public abstract class Language
    {
        // Lets one caller at a time download the list, so that the others wait for it instead of downloading it again.
        // Waiting cannot freeze a window for good: the one who has the gate never needs the thread of the window.
        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private volatile byte[]? _list;
        private volatile WordIndex? _index;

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

        /// <summary>
        /// Tells whether the list has the word. Capital letters make no difference.
        /// The first call downloads and prepares the list. After that it is immediate.
        /// </summary>
        /// <param name="word">The whole word.</param>
        /// <param name="ignoreAccents">If true, accents make no difference, as in <see cref="Search"/>. If false, they have to be the same.</param>
        public bool HasWord(string word, bool ignoreAccents = true)
        {
            return GetIndex().Has(word, ignoreAccents);
        }

        /// <summary>
        /// Does the same as <see cref="HasWord"/>, without keeping the caller waiting.
        /// </summary>
        /// <inheritdoc cref="HasWord" path="/param"/>
        public Task<bool> HasWordAsync(string word, bool ignoreAccents = true)
        {
            return Task.Run(async () => (await GetIndexAsync().ConfigureAwait(false)).Has(word, ignoreAccents));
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

        private WordIndex GetIndex()
        {
            if (_index is WordIndex index)
                return index;

            byte[] list = GetList();
            _gate.Wait();
            try
            {
                return _index ??= new WordIndex(list, GetType().Name);
            }
            finally
            {
                _gate.Release();
            }
        }

        private async Task<WordIndex> GetIndexAsync()
        {
            if (_index is WordIndex index)
                return index;

            byte[] list = await GetListAsync().ConfigureAwait(false);
            await _gate.WaitAsync().ConfigureAwait(false);
            try
            {
                return _index ??= new WordIndex(list, GetType().Name);
            }
            finally
            {
                _gate.Release();
            }
        }
    }
}

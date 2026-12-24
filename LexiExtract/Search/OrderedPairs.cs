namespace LexiExtract
{
    /// <summary>
    /// Pairs of texts that keep the order in which they were added. A new value for an old key takes the place of the old value.
    /// </summary>
    internal sealed class OrderedPairs
    {
        private readonly List<string> _keys = new List<string>();
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        internal string this[string key]
        {
            get => _values[key];
            set
            {
                if (!_values.ContainsKey(key))
                    _keys.Add(key);
                _values[key] = value;
            }
        }

        internal IReadOnlyList<string> Keys => _keys;

        internal bool Contains(string key) => _values.ContainsKey(key);
    }
}

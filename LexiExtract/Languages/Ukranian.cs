namespace LexiExtract.Languages
{
    /// <summary>
    /// The old, misspelled name of <see cref="Ukrainian"/>. It stays so that existing code keeps working.
    /// </summary>
    [Obsolete("The name is misspelled. Use Ukrainian instead.")]
    public class Ukranian : Ukrainian
    {
        internal override string Folder => "Ukrainian";
        internal override string[] Codes => Array.Empty<string>();
    }
}

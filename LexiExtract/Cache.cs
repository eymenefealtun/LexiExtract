using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace LexiExtract
{
    /// <summary>
    /// The lists that are saved on this computer. A file has a digest of all that follows, the ETag, a line break and the list as it was sent.
    /// The ETag is a mark that GitHub gives to a file. It changes with the content.
    /// </summary>
    internal static class Cache
    {
        private const int DigestSize = 32;

        private static volatile string? _folder; // No list is saved until UseCache() is called.

        internal static void Use(string? folder)
        {
            if (folder == null)
            {
                string? caches = Environment.GetEnvironmentVariable("XDG_CACHE_HOME");
                folder = Path.Combine(string.IsNullOrEmpty(caches) ? "~/.cache" : caches, "lexiextract");
            }
            if (folder == "~" || folder.StartsWith("~/", StringComparison.Ordinal) || folder.StartsWith("~\\", StringComparison.Ordinal))
                folder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + folder.Substring(1);
            _folder = Path.GetFullPath(folder);
        }

        /// <summary>
        /// Returns a saved list, or null where there is none or it is damaged.
        /// </summary>
        internal static SavedList? Read(string language)
        {
            string? folder = _folder;
            if (folder == null)
                return null;

            try
            {
                byte[] file;
                // Another program may put a newer list in its place while this one is being read.
                using (FileStream stream = new FileStream(GetPath(folder, language), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (MemoryStream content = new MemoryStream((int)stream.Length))
                {
                    stream.CopyTo(content);
                    file = content.ToArray();
                }

                int end = Array.IndexOf(file, (byte)'\n', Math.Min(DigestSize, file.Length));
                if (end == -1 || !SHA256.HashData(file.AsSpan(DigestSize)).AsSpan().SequenceEqual(file.AsSpan(0, DigestSize)))
                    return null;
                return new SavedList(Encoding.UTF8.GetString(file, DigestSize, end - DigestSize), file.AsSpan(end + 1).ToArray());
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return null;
            }
        }

        internal static void Save(string language, SavedList list)
        {
            string? folder = _folder;
            if (folder == null)
                return;

            string path = GetPath(folder, language);
            string unfinished = $"{path}.{Guid.NewGuid():N}";
            try
            {
                byte[] etag = Encoding.UTF8.GetBytes(list.ETag + "\n");
                using (IncrementalHash digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
                {
                    digest.AppendData(etag);
                    digest.AppendData(list.Content);
                    Directory.CreateDirectory(folder);
                    using (FileStream file = File.Create(unfinished))
                    {
                        file.Write(digest.GetHashAndReset());
                        file.Write(etag);
                        file.Write(list.Content);
                    }
                }
                Move(unfinished, path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Trace.TraceWarning($"LexiExtract could not save the list in {folder}: {error.Message}");
                Delete(unfinished);
            }
        }

        private static string GetPath(string folder, string language)
        {
            return Path.Combine(folder, $"{language}.lexiextract");
        }

        /// <summary>
        /// Puts the new file in its place in one step, so that no other program ever reads half of a list.
        /// </summary>
        private static void Move(string unfinished, string path)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    File.Move(unfinished, path, true);
                    return;
                }
                catch (Exception error) when (attempt < 5 && (error is IOException || error is UnauthorizedAccessException))
                {
                    Thread.Sleep(100); // Windows refuses it for the moment in which another program has the old file open.
                }
            }
        }

        private static void Delete(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // It was never created, or nothing can be done about it.
            }
        }
    }

    /// <summary>A list as GitHub has sent it, and the mark that came with it.</summary>
    internal sealed record SavedList(string ETag, byte[] Content);
}

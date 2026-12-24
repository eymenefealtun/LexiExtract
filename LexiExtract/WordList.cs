using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace LexiExtract
{
    /// <summary>
    /// Reads a list as GitHub sends it. Most lists are packed with gzip, which takes about five times less memory than the text. A few are plain text.
    /// </summary>
    internal static class WordList
    {
        private const int ChunkSize = 1 << 20;

        /// <summary>
        /// Tells whether the list has arrived up to its end.
        /// </summary>
        /// <param name="content">The list as it was sent.</param>
        /// <param name="isLengthKnown">Whether the server has told the length, so that a missing end has already raised an error.</param>
        internal static bool IsComplete(byte[] content, bool isLengthKnown)
        {
            if (!IsPacked(content))
                return isLengthKnown;

            // .NET reads half of a packed file without an error. Only the last four bytes, the length of the text, tell.
            try
            {
                long length = 0;
                byte[] buffer = new byte[ChunkSize];
                using (Stream stream = Open(content))
                    for (int read; (read = stream.Read(buffer, 0, buffer.Length)) > 0;)
                        length += read;
                return length > 0 && (uint)length == GetLength(content);
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        /// <summary>
        /// Cuts the list at commas into texts that do not take much memory to work on.
        /// </summary>
        internal static IEnumerable<string> Chunks(byte[] content)
        {
            using (Stream stream = Open(content))
            {
                byte[] buffer = new byte[ChunkSize];
                int length = 0;
                bool isFirst = true;

                for (int read; (read = stream.Read(buffer, length, buffer.Length - length)) > 0;)
                {
                    length += read;
                    if (length < buffer.Length)
                        continue;

                    int end = Array.LastIndexOf(buffer, (byte)',');
                    if (end == -1)
                    {
                        Array.Resize(ref buffer, buffer.Length * 2);
                        continue;
                    }
                    yield return Decode(buffer, end, isFirst);
                    isFirst = false;
                    length -= end + 1;
                    Array.Copy(buffer, end + 1, buffer, 0, length);
                }

                yield return Decode(buffer, length, isFirst);
            }
        }

        internal static string[] Split(byte[] content)
        {
            List<string[]> parts = Chunks(content).Select(chunk => chunk.Split(',')).ToList();
            string[] words = new string[parts.Sum(part => part.Length)];
            int start = 0;
            foreach (string[] part in parts)
            {
                part.CopyTo(words, start);
                start += part.Length;
            }
            return words;
        }

        /// <summary>
        /// Returns the length of the text in bytes.
        /// </summary>
        internal static long GetLength(byte[] content)
        {
            // gzip ends with it.
            return IsPacked(content) ? BinaryPrimitives.ReadUInt32LittleEndian(content.AsSpan(content.Length - 4)) : content.Length;
        }

        private static bool IsPacked(byte[] content)
        {
            return content.Length >= 2 && content[0] == 0x1F && content[1] == 0x8B;
        }

        private static Stream Open(byte[] content)
        {
            Stream stream = new MemoryStream(content);
            return IsPacked(content) ? new GZipStream(stream, CompressionMode.Decompress) : stream;
        }

        private static string Decode(byte[] buffer, int length, bool isStartOfFile)
        {
            string text = Encoding.UTF8.GetString(buffer, 0, length);
            return isStartOfFile ? text.TrimStart('\uFEFF') : text;
        }
    }
}

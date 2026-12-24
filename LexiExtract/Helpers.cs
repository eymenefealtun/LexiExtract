using System.Net;

namespace LexiExtract
{
    internal static class Helpers
    {
        private static string baseUrl = "https://raw.githubusercontent.com/eymenefealtun/all-words-in-all-languages/main/";
        private static readonly HttpClient _httpClient = new HttpClient() { Timeout = Timeout.InfiniteTimeSpan };

        // A download is given up when nothing arrives for this many milliseconds, however long all of it takes.
        private static int timeout = 30000;

        internal static string GetMainUrl(string language)
        {
            string name = Uri.EscapeDataString(language);
            return baseUrl + $"{name}/{name}.txt";
        }

        /// <summary>
        /// Returns the list as it is sent, see <see cref="WordList"/>.
        /// </summary>
        internal static byte[] Download(string language)
        {
#pragma warning disable SYSLIB0014 // The exceptions of HttpClient are others, and existing code would not catch them.
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(GetMainUrl(language));
#pragma warning restore SYSLIB0014
            request.Timeout = timeout;
            request.ReadWriteTimeout = timeout;
            request.Headers["Accept-Encoding"] = "gzip";

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (MemoryStream content = new MemoryStream())
            {
                stream.CopyTo(content);
                bool isLengthKnown = response.ContentLength >= 0 || response.Headers["Transfer-Encoding"] != null;
                return Check(content.ToArray(), isLengthKnown);
            }
        }

        internal static async Task<byte[]> DownloadAsync(string language)
        {
            using (CancellationTokenSource timer = new CancellationTokenSource(timeout))
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, GetMainUrl(language)))
            {
                try
                {
                    request.Headers.TryAddWithoutValidation("Accept-Encoding", "gzip");

                    using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timer.Token).ConfigureAwait(false))
                    {
                        response.EnsureSuccessStatusCode();

                        using (Stream stream = await response.Content.ReadAsStreamAsync(timer.Token).ConfigureAwait(false))
                        using (MemoryStream content = new MemoryStream())
                        {
                            byte[] buffer = new byte[81920];
                            int read;
                            do
                            {
                                timer.CancelAfter(timeout);
                                read = await stream.ReadAsync(buffer, timer.Token).ConfigureAwait(false);
                                content.Write(buffer, 0, read);
                            } while (read > 0);

                            bool isLengthKnown = response.Content.Headers.ContentLength != null || response.Headers.TransferEncodingChunked == true;
                            return Check(content.ToArray(), isLengthKnown);
                        }
                    }
                }
                catch (IOException error)
                {
                    throw new HttpRequestException(error.Message, error);
                }
                catch (OperationCanceledException error)
                {
                    throw new TaskCanceledException("The word list could not be downloaded in time.", new TimeoutException(error.Message, error));
                }
            }
        }

        private static byte[] Check(byte[] content, bool isLengthKnown)
        {
            // A browser checks the length itself, but does not always tell it.
            if (!WordList.IsComplete(content, isLengthKnown || OperatingSystem.IsBrowser()))
                throw new IOException("The word list has not arrived completely.");

            return content;
        }
    }
}

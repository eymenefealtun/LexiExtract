using System.Net;

namespace LexiExtract
{
    internal static class Helpers
    {
        private static string baseUrl = "https://raw.githubusercontent.com/eymenefealtun/all-words-in-all-languages/main/";
        private static readonly HttpClient _httpClient = new HttpClient() { Timeout = Timeout.InfiniteTimeSpan };

        // A download is given up when nothing arrives for this many milliseconds, however long all of it takes.
        private static int timeout = 30000;

        // For the answer of GitHub when there is a saved list, which can be used instead.
        private static int checkTimeout = 5000;

        internal static string GetMainUrl(string language)
        {
            string name = Uri.EscapeDataString(language);
            return baseUrl + $"{name}/{name}.txt";
        }

        /// <summary>
        /// Returns the list as it is sent, see <see cref="WordList"/>. One that is saved is downloaded only if it has changed on GitHub.
        /// </summary>
        internal static byte[] Download(string language)
        {
            SavedList? saved = Cache.Read(language);
            try
            {
#pragma warning disable SYSLIB0014 // The exceptions of HttpClient are others, and existing code would not catch them.
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(GetMainUrl(language));
#pragma warning restore SYSLIB0014
                request.Timeout = saved == null ? timeout : checkTimeout;
                request.ReadWriteTimeout = timeout;
                request.Headers["Accept-Encoding"] = "gzip";
                if (!string.IsNullOrEmpty(saved?.ETag))
                    request.Headers["If-None-Match"] = saved.ETag;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (MemoryStream content = new MemoryStream())
                {
                    stream.CopyTo(content);
                    bool isLengthKnown = response.ContentLength >= 0 || response.Headers["Transfer-Encoding"] != null;
                    return CheckAndSave(language, response.Headers["ETag"], content.ToArray(), isLengthKnown);
                }
            }
            catch (Exception error) when (saved != null && (error is WebException || error is IOException))
            {
                // GitHub cannot be reached, or it has answered that the saved list is still the current one (304).
                return saved.Content;
            }
        }

        internal static async Task<byte[]> DownloadAsync(string language)
        {
            SavedList? saved = Cache.Read(language);
            using (CancellationTokenSource timer = new CancellationTokenSource(saved == null ? timeout : checkTimeout))
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, GetMainUrl(language)))
            {
                try
                {
                    request.Headers.TryAddWithoutValidation("Accept-Encoding", "gzip");
                    if (!string.IsNullOrEmpty(saved?.ETag))
                        request.Headers.TryAddWithoutValidation("If-None-Match", saved.ETag);

                    using (HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timer.Token).ConfigureAwait(false))
                    {
                        if (saved != null && response.StatusCode == HttpStatusCode.NotModified)
                            return saved.Content;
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
                            return CheckAndSave(language, response.Headers.ETag?.ToString(), content.ToArray(), isLengthKnown);
                        }
                    }
                }
                catch (Exception error) when (saved != null && (error is HttpRequestException || error is IOException || error is OperationCanceledException))
                {
                    return saved.Content;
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

        private static byte[] CheckAndSave(string language, string? etag, byte[] content, bool isLengthKnown)
        {
            // A browser checks the length itself, but does not always tell it.
            if (!WordList.IsComplete(content, isLengthKnown || OperatingSystem.IsBrowser()))
                throw new IOException("The word list has not arrived completely.");

            Cache.Save(language, new SavedList(etag ?? "", content));
            return content;
        }
    }
}

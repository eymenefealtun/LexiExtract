using System.Net;
using System.Text;

namespace LexiExtract
{
    internal static class Helpers
    {
        private static string baseUrl = "https://raw.githubusercontent.com/eymenefealtun/all-words-in-all-languages/main/";
        private static HttpClient _httpClient = CreateClient();

        internal static string GetMainUrl(string language)
        {
            string name = Uri.EscapeDataString(language);
            return baseUrl + $"{name}/{name}.txt";
        }

        // The largest lists are close to 100 MB. Compressed they are several times smaller, so that
        // a slow connection does not run into the time limit of HttpClient (100 seconds).
        private static HttpClient CreateClient()
        {
            HttpClientHandler handler = new HttpClientHandler();
            if (handler.SupportsAutomaticDecompression)
                handler.AutomaticDecompression = DecompressionMethods.All;
            return new HttpClient(handler);
        }

        internal static string[] ExtractArray(string url)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.AutomaticDecompression = DecompressionMethods.All;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader readStream = new StreamReader(stream, Encoding.UTF8))
                return readStream.ReadToEnd().Split(',');
        }

        internal async static Task<string[]> ExtractArrayAsync(string url)
        {
            using (HttpResponseMessage response = await _httpClient.GetAsync(url).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                string content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return content.Split(',');
            }
        }


    }
}

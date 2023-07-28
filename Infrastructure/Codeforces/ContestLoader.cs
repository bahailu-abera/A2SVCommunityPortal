using System.Net;
using System.Text;
using System.Text.Json;

using Application.Contracts.Infrastructure;

using HtmlAgilityPack;

namespace Infrastructure.Codeforces
{
    public class ContestLoader : IContestLoader
    {
        private readonly HttpClient _client;
        private readonly string _handleOrEmail;
        private readonly string _password;
        private readonly CodeforceUrl _codeforceUrl;

        public ContestLoader(string baseUrl, string handleOrEmail, string password)
        {
            var cookieContainer = new CookieContainer();

            var handler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                UseCookies = true,
                AllowAutoRedirect = true,
            };

            _client = new HttpClient(handler);
            _handleOrEmail = handleOrEmail;
            _password = password;
            _codeforceUrl = new CodeforceUrl(baseUrl, "enter", string.Empty);

            LoginAsync().ConfigureAwait(false);
        }

        public async Task LoginAsync()
        {
            string loginUrl = _codeforceUrl.GetEnterUrl();

            var response = await _client.GetAsync(loginUrl);

            var doc = new HtmlDocument();
            doc.LoadHtml(await response.Content.ReadAsStringAsync());

            string csrfToken = doc.DocumentNode.SelectSingleNode("/html/body/span").Attributes[
                "data-csrf"
            ].Value;

            var form = new MultipartFormDataContent
            {
                { new StringContent(_handleOrEmail), "handleOrEmail" },
                { new StringContent("enter"), "action" },
                { new StringContent(_password), "password" },
                { new StringContent(csrfToken), "csrf_token" },
            };

            var request = new HttpRequestMessage(HttpMethod.Post, loginUrl) { Content = form, };

            await _client.SendAsync(request);
        }

        public async Task<string> GetProblemsPageAsync(long gymId)
        {
            var response = await _client.GetAsync(_codeforceUrl.GetProblemsUrl(gymId));

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetStandingsPageAsync(
            long gymId,
            int page = 1,
            bool showUnofficial = false
        )
        {
            string standingsUrl = _codeforceUrl.GetStandingUrl(gymId, page);

            var payload = new
            {
                newShowUnofficialValue = showUnofficial,
                action = "toggleShowUnofficial",
            };

            await _client.PostAsync(
                standingsUrl,
                new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                )
            );

            var response = await _client.GetAsync(standingsUrl);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetStatusPageAsync(long gymId, int page = 1)
        {
            string statusUrl = _codeforceUrl.GetStatusUrl(gymId, page);

            var response = await _client.GetAsync(statusUrl);

            return await response.Content.ReadAsStringAsync();
        }
    }
}

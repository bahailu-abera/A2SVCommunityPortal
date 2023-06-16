using System.Net;
using System.Text;
using System.Text.Json;
using Application.Contracts.Infrastructure;
using HtmlAgilityPack;

namespace Infrastructure.codeforces;

public class ContestLoader: IContestLoader
{
    private const string BaseUrl = "https://codeforces.com/gym/";
        
    private readonly HttpClient _client;
    private readonly HttpClientHandler _handler;
    private readonly string _handleOrEmail, _password; 
    
    public ContestLoader(string handleOrEmail, string password)
    {
        var cookieContainer = new CookieContainer();

        var handler = new HttpClientHandler
        {
            CookieContainer = cookieContainer,
            UseCookies = true,
            AllowAutoRedirect = true 
        };
        
        _client = new HttpClient(handler);
        _handleOrEmail = handleOrEmail;
        _password = password;
        _handler = handler;

        Login().ConfigureAwait(false);
    }

    public async Task Login()
    {
        const string loginUrl = "https://codeforces.com/" + "enter";
        
        var response = await _client.GetAsync(loginUrl);
        	
        var doc = new HtmlDocument();
        doc.LoadHtml(await response.Content.ReadAsStringAsync());
        
        var csrfToken = doc.DocumentNode.SelectSingleNode("/html/body/span").Attributes["data-csrf"].Value;

        var form = new MultipartFormDataContent();
        form.Add(new StringContent(_handleOrEmail), "handleOrEmail");
        form.Add(new StringContent("enter"), "action");
        form.Add(new StringContent(_password), "password");
        form.Add(new StringContent(csrfToken), "csrf_token");
        
        var request = new HttpRequestMessage(HttpMethod.Post, loginUrl);
        request.Content = form;

        await _client.SendAsync(request);
    }
    
    public async Task<string> GetProblemsPage(long gymId) 
    {
        var problemsUrl = BaseUrl + gymId;

        var response = await _client.GetAsync(problemsUrl);

        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> GetStandingsPage(long gymId, int page = 1, bool showUnofficial = false)
    {
        var standingsUrl = BaseUrl + gymId + "/standings/page/" + page;
        
        var payload = new
        {
            newShowUnofficialValue= showUnofficial,
            action = "toggleShowUnofficial"
        };
        
        await _client.PostAsync(standingsUrl, new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));

        var response = await _client.GetAsync(standingsUrl);

        return await response.Content.ReadAsStringAsync();
    }
    
    public async Task<string> GetStatusPage(long gymId, int page = 1)
    {
        var statusUrl = BaseUrl + gymId + "/status?pageIndex=" + page + "&order=BY_JUDGED_DESC";

        var response = await _client.GetAsync(statusUrl);
        
        return await response.Content.ReadAsStringAsync();
    }
}
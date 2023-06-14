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
    private readonly string _handleOrEmail, _password; 
    
    public ContestLoader(string handleOrEmail, string password)
    {

        _handleOrEmail = handleOrEmail;
        _password = password;
        
        var cookieContainer = new CookieContainer();
        cookieContainer.Add(new Cookie("39ce7", "CFFD8Zol") { Domain = "codeforces.com" });
        cookieContainer.Add(new Cookie("JSESSIONID", "AF7BFB782F61BA8B3F1A6333D3E1579A-n1") { Domain = "codeforces.com" });
        cookieContainer.Add(new Cookie("X-User-Sha1", "8e289d0af990a6d9e46312cf2cafb9a277e36bde") { Domain = "codeforces.com" });

        var handler = new HttpClientHandler
        {
            CookieContainer = cookieContainer,
            UseCookies = true,
            AllowAutoRedirect = true 
        };
        
        _client = new HttpClient(handler);
    }

    public async Task Login()
    {
        const string loginUrl = BaseUrl + "enter";
        
        var response = await _client.GetAsync(loginUrl);
        	
        var doc = new HtmlDocument();
        doc.LoadHtml(await response.Content.ReadAsStringAsync());
        
        var csrfToken = doc.DocumentNode.SelectSingleNode("/html/body/span").Attributes["data-csrf"].Value;
        
        var data = new
        {
        	handleOrEmail = _handleOrEmail,
        	action = "enter",
        	password = _password,
        	csrf_token = csrfToken
        };	
        
        await _client.PostAsync(loginUrl, new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json"));         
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
using System.Globalization;
using Application.Common;
using Application.Contracts.Infrastructure;
using HtmlAgilityPack;

namespace Infrastructure.codeforces;

public class ContestParser: IContestParser
{
    private readonly IContestLoader _contestLoader;
    
    public ContestParser(IContestLoader contestLoader)
    {
        _contestLoader = contestLoader;
    }

    public async Task<ContestParsed> GetContest(int gymId)
    {
        var numberOfStandingsPages = GetNumberOfPages(await _contestLoader.GetStandingsPage(gymId));
        var numberOfStatusPages = GetNumberOfPages(await _contestLoader.GetStatusPage(gymId));

        var contest = new ContestParsed()
        {
            problems = GetProblems(await _contestLoader.GetProblemsPage(gymId)),
            standings = new List<StandingParsed>(),
            status = new List<SubmissionParsed>()
        };

        for (var page = 1; page <= numberOfStandingsPages; ++page)
        {
            contest.standings.AddRange(GetContestStandings(await _contestLoader.GetStandingsPage(gymId, page)));
        }
        
        for (var page = 1; page <= numberOfStatusPages; ++page)
        {
            contest.status.AddRange(GetContestStatus(await _contestLoader.GetStatusPage(gymId, page)));
        }
        
        return contest;
    }

    private List<string> GetProblems(string problemsPage)
    {
        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(problemsPage);
        
        var table = htmlDoc.DocumentNode.SelectSingleNode("//*[@id=\"pageContent\"]/div[2]/div[6]/table");

        List<string> problems = new();
        
        foreach (var row in table.Descendants("tr"))    
        {
            var tds = row.Descendants("td").ToList();
            if (tds.Any() && tds[0].InnerText.Trim().Any()) problems.Add(tds[0].InnerText.Trim());
        }

        return problems;
    }

    private int GetNumberOfPages(string page)
    {
        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(page);

        var pages = htmlDoc.DocumentNode.Descendants("span")
            .Where(n => n.Attributes["class"] != null && n.Attributes["class"].Value.Contains("page-index")).ToList();

        return pages.Any() ? pages.Count : 1;
    }

    public List<SubmissionParsed> GetContestStatus(string page)
    {
        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(page);

        var submissions = htmlDoc.DocumentNode.Descendants()
            .Where(n => n.Attributes["data-submission-id"] != null).ToList();
        
        if (!submissions.Any())
            throw new Exception("No submissions found");

        List<SubmissionParsed> contestStatus = new();
        
        foreach (var submission in submissions)    
        {
            var data = submission.Descendants("td").Select(x => x.InnerText.Trim()).ToList();
            
            if (!data.Any())
                throw new Exception("No Data found for a submission");
            
            var link = data[0];
            var datetime = DateTime.ParseExact(data[1], "MMM/dd/yyyy HH:mm", CultureInfo.InvariantCulture);
            var handle = data[2].ToLower();
            var problem = data[3].Split("-")[0].Trim();
            var verdict = data[5];

            contestStatus.Add(new SubmissionParsed()
                { link = link, datetime = datetime, handle = handle, problem = problem, verdict = verdict });
        }

        return contestStatus;
    }

    public List<StandingParsed> GetContestStandings(string page)
    {
        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(page);

        var standings = htmlDoc.DocumentNode.Descendants("tr").Where(standing =>
        {
            var data = standing.Descendants("td").ToList();
            int dummy;
            return data.Any() && int.TryParse(data[0].InnerText.Trim(), out dummy);
        });
        
        List<StandingParsed> contestStandings = new();
        
        foreach (var standing in standings)
        {
            var data = standing.Descendants("td").ToList();
            
            var rank = int.Parse(data[0].InnerText);
            var handle = data[1].SelectSingleNode("a").InnerText.Trim().ToLower();
            var solved = int.Parse(data[2].InnerText);
            
            contestStandings.Add(new StandingParsed(){rank = rank, handle = handle, solved = solved});
        }

        return contestStandings;
    }
}
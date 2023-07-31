using System.Globalization;

using Application.Common;
using Application.Common.Exceptions;

using Domain.Common;

using HtmlAgilityPack;

namespace Infrastructure.Codeforces
{
    public static class ContestParserUtils
    {
        public static List<string> GetProblems(string problemsPage)
        {
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(problemsPage);

            var table = htmlDoc.DocumentNode.SelectSingleNode(
                "//*[@id=\"pageContent\"]/div[2]/div[6]/table"
            );

            return table
                .Descendants("tr")
                .Select(row => row.Descendants("td").FirstOrDefault())
                .Where(td => td != null && td.InnerText.Trim().Any())
                .Select(td => td.InnerText.Trim())
                .ToList();
        }

        public static int GetNumberOfPages(string page)
        {
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(page);

            var pages = htmlDoc.DocumentNode
                .Descendants("span")
                .Where(
                    n =>
                        n.Attributes["class"] != null
                        && n.Attributes["class"].Value.Contains("page-index")
                )
                .ToList();

            return pages.Any() ? pages.Count : 1;
        }

        public static List<SubmissionParsed> GetContestStatus(string page)
        {
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(page);

            var submissions = htmlDoc.DocumentNode
                .Descendants()
                .Where(n => n.Attributes["data-submission-id"] != null)
                .ToList();

            if (!submissions.Any())
            {
                throw new NotFoundException("No submissions found", null);
            }

            return submissions
                .Select(submission =>
                {
                    var data = submission
                        .Descendants("td")
                        .Select(x => x.InnerText.Trim())
                        .ToList();

                    if (!data.Any())
                    {
                        throw new NotFoundException("No Data found for a submission", null);
                    }

                    string link = data[0];

                    var datetime = DateTime.ParseExact(
                        data[1],
                        "MMM/dd/yyyy HH:mm",
                        CultureInfo.InvariantCulture
                    );

                    string handle = data[2].ToLower();
                    string problem = data[3].Split("-")[0].Trim();
                    var verdict =
                        data[5] == "Accepted"
                            ? VerdictStatus.Accepted
                            : VerdictStatus.WrongSubmission;

                    return new SubmissionParsed()
                    {
                        Link = link,
                        DateTime = datetime,
                        Handle = handle,
                        Problem = problem,
                        Verdict = verdict
                    };
                })
                .ToList();
        }

        public static List<StandingParsed> GetContestStandings(string page)
        {
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(page);

            return htmlDoc.DocumentNode
                .Descendants("tr")
                .Where(
                    standing =>
                        standing.Descendants("td").Any()
                        && int.TryParse(
                            standing.Descendants("td").First().InnerText.Trim(),
                            out int dummy
                        )
                )
                .Select(
                    standing =>
                        new StandingParsed()
                        {
                            Rank = int.Parse(standing.Descendants("td").First().InnerText),
                            Handle = standing
                                .Descendants("td")
                                .Skip(1)
                                .First()
                                .SelectSingleNode("a")
                                .InnerText.Trim()
                                .ToLower(),
                            Solved = int.Parse(standing.Descendants("td").Skip(2).First().InnerText)
                        }
                )
                .ToList();
        }
    }
}

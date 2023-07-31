using Application.Common;
using Application.Contracts.Infrastructure;

namespace Infrastructure.Codeforces
{
    public class ContestParser : IContestParser
    {
        private readonly IContestLoader _contestLoader;

        public ContestParser(IContestLoader contestLoader)
        {
            _contestLoader = contestLoader;
        }

        public async Task<ContestParsed> GetContestAsync(long gymId)
        {
            int numberOfStandingsPages = ContestParserUtils.GetNumberOfPages(
                await _contestLoader.GetStandingsPageAsync(gymId)
            );

            int numberOfStatusPages = ContestParserUtils.GetNumberOfPages(
                await _contestLoader.GetStatusPageAsync(gymId)
            );

            var contest = new ContestParsed()
            {
                Problems = ContestParserUtils.GetProblems(
                    await _contestLoader.GetProblemsPageAsync(gymId)
                ),
                Standings = new List<StandingParsed>(),
                Submissions = new List<SubmissionParsed>(),
            };

            for (int page = 1; page <= numberOfStandingsPages; ++page)
            {
                contest.Standings.AddRange(
                    ContestParserUtils.GetContestStandings(
                        await _contestLoader.GetStandingsPageAsync(gymId, page)
                    )
                );
            }

            for (int page = 1; page <= numberOfStatusPages; ++page)
            {
                contest.Submissions.AddRange(
                    ContestParserUtils.GetContestStatus(
                        await _contestLoader.GetStatusPageAsync(gymId, page)
                    )
                );
            }

            return contest;
        }
    }
}

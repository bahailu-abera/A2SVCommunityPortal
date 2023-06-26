using Application.Common;

namespace Application.Contracts.Infrastructure;

public interface IContestParser
{
    public Task<ContestParsed> GetContest(long gymId);
    public List<SubmissionParsed> GetContestStatus(string page);
    public List<StandingParsed> GetContestStandings(string page);
}
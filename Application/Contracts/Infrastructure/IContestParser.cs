using Application.Common;

namespace Application.Contracts.Infrastructure
{
    public interface IContestParser
    {
        public Task<ContestParsed> GetContestAsync(long gymId);
    }
}

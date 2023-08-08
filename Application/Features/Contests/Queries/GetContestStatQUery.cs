using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;
using Domain.Entities;
using MediatR;

namespace Application.Features.Contests.Queries
{
    public class GetContestStatQuery : IRequest<CommonResponse<ContestStatDto>> { }

    public class GetContestStatQueryHandler
        : IRequestHandler<GetContestStatQuery, CommonResponse<ContestStatDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetContestStatQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<ContestStatDto>> Handle(
            GetContestStatQuery request,
            CancellationToken cancellationToken
        )
        {
            var contests = await _unitOfWork.ContestsRepository.GetAllAsync();

            var contestStatDto = new ContestStatDto
            {
                TotalContest = contests.Count(),
                CurrentContests = GetCountOfCurrentContests(contests),
                UpcomingContests = GetCountOfUpcomingContests(contests),
            };

            return CommonResponse<ContestStatDto>.Success(contestStatDto);
        }

        private static int GetCountOfCurrentContests(IEnumerable<Contest> contests)
        {
            var currentTime = DateTime.UtcNow;

            var startTimeThreshold = currentTime.AddHours(Contest.ConstestStartHourOffset);

            return contests.Count(c => c.Date.ToUniversalTime() >= startTimeThreshold);
        }

        private static int GetCountOfUpcomingContests(IEnumerable<Contest> contests)
        {
            var currentTime = DateTime.UtcNow;

            return contests.Count(c => c.Date.ToUniversalTime() > currentTime);
        }
    }
}

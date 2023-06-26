using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Contests.Query
{
    public class GetContestStatsQuery : IRequest<CommonResponse<ContestStatDto>>
    {
    }

    public class GetContestStatsQueryHandler : IRequestHandler<GetContestStatsQuery, CommonResponse<ContestStatDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContestStatsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<ContestStatDto>> Handle(GetContestStatsQuery request, CancellationToken cancellationToken)
        {
            var contests = await _unitOfWork.ContestsRepo.GetAllAsync();

            var contestStatDto = new ContestStatDto
            {
                TotalContest = contests.Count(),
                CurrentContests = GetCountOfCurrentContests(contests),
                UpcomingContests = GetCountOfUpcomingContests(contests)
            };

            return CommonResponse<ContestStatDto>.Success(contestStatDto);
        }

        private int GetCountOfCurrentContests(IEnumerable<Contest> contests)
        {
            var currentTime = DateTime.UtcNow;
            var startTimeThreshold = currentTime.AddHours(-2);
            return contests.Count(c => DateTime.SpecifyKind(c.Date, DateTimeKind.Utc) >= startTimeThreshold);
        }

        private int GetCountOfUpcomingContests(IEnumerable<Contest> contests)
        {
            var currentTime = DateTime.UtcNow;
            return contests.Count(c => DateTime.SpecifyKind(c.Date, DateTimeKind.Utc) > currentTime);
        }

    }
}

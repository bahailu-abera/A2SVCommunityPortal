using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Contests.Queries
{
    public class GetAllUpcomingContestQuery : IRequest<CommonResponse<List<ContestDto>>> { }

    public class GetAllUpcomingContestQueryHandler
        : IRequestHandler<GetAllUpcomingContestQuery, CommonResponse<List<ContestDto>>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public GetAllUpcomingContestQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<ContestDto>>> Handle(
            GetAllUpcomingContestQuery request,
            CancellationToken cancellationToken
        )
        {
            var contests = await _unitOfWork.ContestsRepository.GetAllUpcomingContestAsync();

            var result = _mapper.Map<List<ContestDto>>(contests);

            return CommonResponse<List<ContestDto>>.Success(result);
        }
    }
}

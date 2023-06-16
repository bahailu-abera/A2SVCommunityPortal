using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Contests.Query
{
    public class GetAllContestWithStandingsQuery : IRequest<CommonResponse<List<ContestDto>>>
    {
    }

    public class GetAllContestWithStandingsQueryHandler : IRequestHandler<GetAllContestWithStandingsQuery, CommonResponse<List<ContestDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllContestWithStandingsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<List<ContestDto>>> Handle(GetAllContestWithStandingsQuery request, CancellationToken cancellationToken)
        {
            var contest = await _unitOfWork.ContestsRepo.GetAllContestWithStandings();

            var result = _mapper.Map<List<ContestDto>>(contest);
            return CommonResponse<List<ContestDto>>.Success(result);
        }
    }
}
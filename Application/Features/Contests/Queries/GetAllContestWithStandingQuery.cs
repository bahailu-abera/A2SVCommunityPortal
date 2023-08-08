using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Contests.Queries
{
    public class GetAllContestWithStandingQuery : IRequest<CommonResponse<List<ContestDto>>> { }

    public class GetAllContestWithStandingQueryHandler
        : IRequestHandler<GetAllContestWithStandingQuery, CommonResponse<List<ContestDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllContestWithStandingQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<ContestDto>>> Handle(
            GetAllContestWithStandingQuery request,
            CancellationToken cancellationToken
        )
        {
            var contest = await _unitOfWork.ContestsRepository.GetAllContestWithStandingAsync();

            var result = _mapper.Map<List<ContestDto>>(contest);

            return CommonResponse<List<ContestDto>>.Success(result);
        }
    }
}

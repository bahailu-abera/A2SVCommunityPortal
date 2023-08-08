using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Contests.Queries
{
    public class GetAllContestQuery : IRequest<CommonResponse<List<ContestDto>>> { }

    public class GetAllContestQueryHandler
        : IRequestHandler<GetAllContestQuery, CommonResponse<List<ContestDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllContestQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<ContestDto>>> Handle(
            GetAllContestQuery request,
            CancellationToken cancellationToken
        )
        {
            var contest = await _unitOfWork.ContestsRepository.GetAllSortedByTimeAsync();

            var result = _mapper.Map<List<ContestDto>>(contest);

            return CommonResponse<List<ContestDto>>.Success(result);
        }
    }
}

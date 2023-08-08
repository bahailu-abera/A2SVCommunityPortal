using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Contests.Queries
{
    public class GetAllRecentContestQuery : IRequest<CommonResponse<List<ContestDto>>> { }

    public class GetAllRecentContestQueryHandler
        : IRequestHandler<GetAllRecentContestQuery, CommonResponse<List<ContestDto>>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public GetAllRecentContestQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<ContestDto>>> Handle(
            GetAllRecentContestQuery request,
            CancellationToken cancellationToken
        )
        {
            var contests = await _unitOfWork.ContestsRepository.GetAllRecentContestAsync();

            var result = _mapper.Map<List<ContestDto>>(contests);

            return CommonResponse<List<ContestDto>>.Success(result);
        }
    }
}

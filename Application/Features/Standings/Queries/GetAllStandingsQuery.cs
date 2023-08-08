using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Standings.Queries
{
    public class GetAllStandingsQuery : IRequest<CommonResponse<List<StandingDto>>> { }

    public class GetAllStandingsQueryHandler
        : IRequestHandler<GetAllStandingsQuery, CommonResponse<List<StandingDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllStandingsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<StandingDto>>> Handle(
            GetAllStandingsQuery request,
            CancellationToken cancellationToken
        )
        {
            var standings = await _unitOfWork.StandingsRepository.GetAllAsync();

            var result = _mapper.Map<List<StandingDto>>(standings);
            return CommonResponse<List<StandingDto>>.Success(result);
        }
    }
}

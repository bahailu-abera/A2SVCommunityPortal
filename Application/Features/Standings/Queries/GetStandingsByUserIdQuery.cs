using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Standings.Queries
{
    public class GetStandingsByUserIdQuery : IRequest<CommonResponse<List<StandingDto>>>
    {
        public String UserId { get; set; }
    }

    public class GetStandingsByUserIdQueryHandler
        : IRequestHandler<GetStandingsByUserIdQuery, CommonResponse<List<StandingDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetStandingsByUserIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<StandingDto>>> Handle(
            GetStandingsByUserIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var standings = await _unitOfWork.StandingsRepository.GetStandingsByUserId(
                request.UserId
            );

            var result = _mapper.Map<List<StandingDto>>(standings);
            return CommonResponse<List<StandingDto>>.Success(result);
        }
    }
}

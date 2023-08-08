using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Standings.Queries
{
    public class GetStandingByIdQuery : IRequest<CommonResponse<StandingDto>>
    {
        public long Id { get; set; }
    }

    public class GetStandingByIdQueryHandler
        : IRequestHandler<GetStandingByIdQuery, CommonResponse<StandingDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetStandingByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<StandingDto>> Handle(
            GetStandingByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var standing = await _unitOfWork.StandingsRepository.GetByIdAsync(request.Id);
            var result = _mapper.Map<StandingDto>(standing);
            return CommonResponse<StandingDto>.Success(result);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Dtos;
using AutoMapper;

using MediatR;

namespace Application.Features.ApplicationEntities.Queries
{
    public class GetAllApplicationQuery : IRequest<CommonResponse<List<ApplicationDto>>> { }

    public class GetAllApplicationQueryHandler
        : IRequestHandler<GetAllApplicationQuery, CommonResponse<List<ApplicationDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllApplicationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<ApplicationDto>>> Handle(
            GetAllApplicationQuery request,
            CancellationToken cancellationToken
        )
        {
            var application = await _unitOfWork.ApplicationRepository.GetAllAsync();

            var result = _mapper.Map<List<ApplicationDto>>(application);

            return CommonResponse<List<ApplicationDto>>.Success(result);
        }
    }
}

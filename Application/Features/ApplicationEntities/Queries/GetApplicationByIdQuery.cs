using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Dtos;
using AutoMapper;

using MediatR;

namespace Application.Features.ApplicationEntities.Queries
{
    public class GetApplicationByIdQuery : IRequest<CommonResponse<ApplicationDto>>
    {
        public long Id { get; set; }
    }

    public class GetApplicationByIdQueryHandler
        : IRequestHandler<GetApplicationByIdQuery, CommonResponse<ApplicationDto>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public GetApplicationByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<ApplicationDto>> Handle(
            GetApplicationByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var application = await _unitOfWork.ApplicationRepository.GetByIdAsync(request.Id);
            var result = _mapper.Map<ApplicationDto>(application);

            return CommonResponse<ApplicationDto>.Success(result);
        }
    }
}

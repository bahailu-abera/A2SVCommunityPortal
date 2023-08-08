using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resources.Dtos;

using AutoMapper;
using MediatR;

namespace Application.Features.Resources.Queries
{
    public class GetResourceById : IRequest<CommonResponse<ResourceDto>>
    {
        public long Id { get; set; }
    }

    public class GetResourceHandler : IRequestHandler<GetResourceById, CommonResponse<ResourceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetResourceHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<ResourceDto>> Handle(
            GetResourceById request,
            CancellationToken cancellationToken
        )
        {
            var resource = await _unitOfWork.ResourceRepository.GetByIdAsync(request.Id);
            if (resource == null)
            {
                return null;
            }

            var resourceDto = _mapper.Map<ResourceDto>(resource);

            return CommonResponse<ResourceDto>.Success(resourceDto);
        }
    }
}

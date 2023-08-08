using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resources.Dtos;

using AutoMapper;
using MediatR;

namespace Application.Features.Resources.Queries
{
    public class GetResources : IRequest<CommonResponse<List<ResourceTopicsDto>>> { }

    public class GetResourceTopicsHandler
        : IRequestHandler<GetResources, CommonResponse<List<ResourceTopicsDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetResourceTopicsHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<ResourceTopicsDto>>> Handle(
            GetResources request,
            CancellationToken cancellationToken
        )
        {
            var resources = await _unitOfWork.ResourceTopicRepository.GetResourceTopics();
            if (resources == null)
            {
                return null;
            }

            var resourceDto = _mapper.Map<List<ResourceTopicsDto>>(resources);

            return CommonResponse<List<ResourceTopicsDto>>.Success(resourceDto);
        }
    }
}

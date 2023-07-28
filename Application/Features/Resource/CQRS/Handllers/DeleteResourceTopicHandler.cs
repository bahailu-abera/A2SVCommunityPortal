using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resource.CQRS.Commands;

using AutoMapper;

using MediatR;

namespace Application.Features.Resource.CQRS.Handlers
{
    public class DeleteResourceTopicHandler
        : IRequestHandler<DeleteResourceTopic, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteResourceTopicHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            DeleteResourceTopic request,
            CancellationToken cancellationToken
        )
        {
            var resourceTopic = await _unitOfWork.ResourceTopicRepository.GetByIdAsync(request.Id);
            if (resourceTopic == null)
            {
                return null;
            }

            _unitOfWork.ResourceTopicRepository.DeleteAsync(resourceTopic);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(resourceTopic.Id);
        }
    }
}

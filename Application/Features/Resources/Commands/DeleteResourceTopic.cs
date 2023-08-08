using Application.Common;
using Application.Contracts.Persistence;
using MediatR;

namespace Application.Features.Resources.Commands
{
    public class DeleteResourceTopic : IRequest<CommonResponse<long>>
    {
        public long Id { get; set; }
    }

    public class DeleteResourceTopicHandler
        : IRequestHandler<DeleteResourceTopic, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteResourceTopicHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

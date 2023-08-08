using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Resources.Commands
{
    public class DeleteResource : IRequest<CommonResponse<long>>
    {
        public long Id { get; set; }
    }

    public class DeleteResourceHandler : IRequestHandler<DeleteResource, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteResourceHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<long>> Handle(
            DeleteResource request,
            CancellationToken cancellationToken
        )
        {
            var resource = await _unitOfWork.ResourceRepository.GetByIdAsync(request.Id);
            if (resource == null)
            {
                return null;
            }

            _unitOfWork.ResourceRepository.DeleteAsync(resource);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(resource.Id);
        }
    }
}

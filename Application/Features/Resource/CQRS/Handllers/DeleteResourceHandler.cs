using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resource.CQRS.Commands;

using AutoMapper;

using MediatR;

namespace Application.Features.Resource.CQRS.Handlers
{
    public class DeleteResourceHandler : IRequestHandler<DeleteResource, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteResourceHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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

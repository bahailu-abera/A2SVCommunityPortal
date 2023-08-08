using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resources.Dtos;
using Application.Features.Resources.Dtos.Validations;

using AutoMapper;

using MediatR;

namespace Application.Features.Resources.Commands
{
    public class UpdateResource : IRequest<CommonResponse<Unit>>
    {
        public UpdateResourceDto UpdateResourceDto { get; set; }
    }

    public class UpdateResourceHandler : IRequestHandler<UpdateResource, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateResourceHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateResource request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateResourceValidator();
            var validationResult = await validator.ValidateAsync(request.UpdateResourceDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var resource = await _unitOfWork.ResourceRepository.GetByIdAsync(
                request.UpdateResourceDto.Id
            );

            if (resource == null)
            {
                return null;
            }

            _mapper.Map(request.UpdateResourceDto, resource);

            _unitOfWork.ResourceRepository.UpdateAsync(resource);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

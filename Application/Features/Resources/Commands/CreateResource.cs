using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resources.Dtos;
using Application.Features.Resources.Dtos.Validations;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Resources.Commands
{
    public class CreateResource : IRequest<CommonResponse<long>>
    {
        public CreateResourceDto Resource { get; set; }
    }

    public class CreateResourceHandler : IRequestHandler<CreateResource, CommonResponse<long>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateResourceHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateResource request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateResourceValidator();
            var validationResult = await validator.ValidateAsync(request.Resource, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var resource = _mapper.Map<Resource>(request.Resource);
            await _unitOfWork.ResourceRepository.AddAsync(resource);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(resource.Id);
        }
    }
}

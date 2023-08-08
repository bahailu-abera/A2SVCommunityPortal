using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dtos;
using Application.Features.SubSteps.Dtos.Validators;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.SubSteps.Commands
{
    public class CreateSubStepCommand : IRequest<CommonResponse<long>>
    {
        public CreateSubStepDto SubStep { get; set; }
    }

    public class CreateSubStepCommandHandler
        : IRequestHandler<CreateSubStepCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateSubStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateSubStepCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateSubStepDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.SubStep,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var subStep = _mapper.Map<SubStep>(request.SubStep);
            await _unitOfWork.SubStepRepository.AddAsync(subStep);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(subStep.Id);
        }
    }
}

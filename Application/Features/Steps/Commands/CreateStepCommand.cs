using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dtos;
using Application.Features.Steps.Dtos.Validators;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Steps.Commands
{
    public class CreateStepCommand : IRequest<CommonResponse<long>>
    {
        public CreateStepDto Step { get; set; }
    }

    public class CreateStepCommandHandler : IRequestHandler<CreateStepCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateStepCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateStepDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(request.Step, cancellationToken);
            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var step = _mapper.Map<Step>(request.Step);
            await _unitOfWork.StepRepository.AddAsync(step);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(step.Id);
        }
    }
}

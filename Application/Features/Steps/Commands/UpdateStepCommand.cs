using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dtos;
using Application.Features.Steps.Dtos.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Steps.Commands
{
    public class UpdateStepCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateStepDto Step { get; set; }
    }

    public class UpdateStepCommandHandler : IRequestHandler<UpdateStepCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateStepCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateStepDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Step, cancellationToken);
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var step = await _unitOfWork.StepRepository.GetByIdAsync(request.Step.Id);
            if (step == null)
            {
                return null;
            }

            _mapper.Map(request.Step, step);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

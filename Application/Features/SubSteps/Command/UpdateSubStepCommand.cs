using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dto;
using Application.Features.SubSteps.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.SubSteps.Command
{
    public class UpdateSubStepCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateSubStepDto SubStep { get; set; }
    }

    public class UpdateSubStepCommandHandler
        : IRequestHandler<UpdateSubStepCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateSubStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateSubStepCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateSubStepDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.SubStep,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var subStep = await _unitOfWork.SubStepRepository.GetByIdAsync(request.SubStep.Id);
            if (subStep == null)
            {
                return null;
            }

            _mapper.Map(request.SubStep, subStep);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

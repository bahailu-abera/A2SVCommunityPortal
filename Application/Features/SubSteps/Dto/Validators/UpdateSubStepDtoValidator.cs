using FluentValidation;

namespace Application.Features.SubSteps.Dto.Validators
{
    public class UpdateSubStepDtoValidator : AbstractValidator<UpdateSubStepDto>
    {
        public UpdateSubStepDtoValidator()
        {
            Include(new ISubStepDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

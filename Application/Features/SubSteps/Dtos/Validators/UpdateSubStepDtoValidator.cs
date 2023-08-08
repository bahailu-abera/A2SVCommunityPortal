using FluentValidation;

namespace Application.Features.SubSteps.Dtos.Validators
{
    public class UpdateSubStepDtoValidator : AbstractValidator<UpdateSubStepDto>
    {
        public UpdateSubStepDtoValidator()
        {
            Include(new SubStepDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

using FluentValidation;

namespace Application.Features.Steps.Dto.Validators
{
    public class UpdateStepDtoValidator : AbstractValidator<UpdateStepDto>
    {
        public UpdateStepDtoValidator()
        {
            Include(new StepDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

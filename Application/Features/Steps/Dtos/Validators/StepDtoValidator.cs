using FluentValidation;

namespace Application.Features.Steps.Dtos.Validators
{
    public class StepDtoValidator : AbstractValidator<IStepDto>
    {
        public StepDtoValidator()
        {
            RuleFor(p => p.StepName)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Description)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Order).NotEmpty().WithMessage("{PropertyName} is required").NotNull();
        }
    }
}

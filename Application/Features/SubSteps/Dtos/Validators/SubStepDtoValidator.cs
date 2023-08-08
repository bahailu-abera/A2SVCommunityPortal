using FluentValidation;

namespace Application.Features.SubSteps.Dtos.Validators
{
    public class SubStepDtoValidator : AbstractValidator<ISubStepDto>
    {
        public SubStepDtoValidator()
        {
            RuleFor(p => p.SubStepName)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.MainStepId)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Description)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Order).NotEmpty().WithMessage("{PropertyName} is required").NotNull();

            RuleFor(p => p.ConstraintSpecification)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .NotNull();
        }
    }
}

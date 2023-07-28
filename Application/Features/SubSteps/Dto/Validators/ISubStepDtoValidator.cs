using FluentValidation;

namespace Application.Features.SubSteps.Dto.Validators
{
    public class ISubStepDtoValidator : AbstractValidator<ISubStepDto>
    {
        public ISubStepDtoValidator()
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

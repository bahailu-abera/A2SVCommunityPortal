using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Steps.Dto.Validators
{
    public class IStepDtoValidator : AbstractValidator<IStepDto>
    {
        public IStepDtoValidator()
        {
            RuleFor(p => p.StepName)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Description)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Order)
                .NotEmpty().WithMessage("{PropertyName} is required")
                .NotNull();
        }
    }
}

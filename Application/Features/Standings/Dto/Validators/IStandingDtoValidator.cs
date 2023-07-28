using FluentValidation;

namespace Application.Features.Standings.Dto.Validators
{
    public class IStandingDtoValidator : AbstractValidator<IStandingDto>
    {
        public IStandingDtoValidator()
        {
            RuleFor(s => s.Rank)
                .GreaterThanOrEqualTo(0)
                .WithMessage("{PropertyName} must be greater than or equal to 0.")
                .NotNull();

            RuleFor(s => s.QuestionsSolved)
                .GreaterThanOrEqualTo(0)
                .WithMessage("{PropertyName} must be greater than or equal to 0.")
                .NotNull();
        }
    }
}

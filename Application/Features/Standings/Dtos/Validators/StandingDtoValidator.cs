using FluentValidation;

namespace Application.Features.Standings.Dtos.Validators
{
    public class StandingDtoValidator : AbstractValidator<IStandingDto>
    {
        public StandingDtoValidator()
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


using FluentValidation;

namespace Application.Features.Standings.Dto.Validators
{
    public class IStandingDtoValidator : AbstractValidator<IStandingDto>
    {
        public IStandingDtoValidator()
        {
            RuleFor(s => s.Rank)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(s => s.QuestionsSolved)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}
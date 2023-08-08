using FluentValidation;

namespace Application.Features.Contests.Dtos.Validators
{
    public class ContestDtoValidator : AbstractValidator<IContestDto>
    {
        public ContestDtoValidator()
        {
            RuleFor(p => p.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(p => p.Date).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(p => p.Description)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(100000)
                .WithMessage("{PropertyName}  must be less than {ComparisonValue} characters.");

            RuleFor(p => p.Link)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(400)
                .WithMessage("{PropertyName}  must be less than {ComparisonValue} characters.");

            RuleFor(p => p.GymId).NotEmpty().WithMessage("{PropertyName} is required.");
        }
    }
}

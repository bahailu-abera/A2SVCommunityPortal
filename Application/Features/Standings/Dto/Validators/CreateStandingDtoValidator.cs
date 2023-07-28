using FluentValidation;

namespace Application.Features.Standings.Dto.Validators
{
    public class CreateStandingDtoValidator : AbstractValidator<CreateStandingDto>
    {
        public CreateStandingDtoValidator()
        {
            Include(new IStandingDtoValidator());
            RuleFor(s => s.UserId).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

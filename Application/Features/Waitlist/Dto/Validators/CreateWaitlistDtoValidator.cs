using FluentValidation;

namespace Application.Features.Waitlists.Dto.Validators
{
    public class CreateWaitlistDtoValidator : AbstractValidator<CreateWaitlistDto>
    {
        public CreateWaitlistDtoValidator()
        {
            // Include(new IWaitlistDtoValidator());
            RuleFor(p => p.AppUserId)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

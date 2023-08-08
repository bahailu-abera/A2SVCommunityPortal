using FluentValidation;

namespace Application.Features.Waitlists.Dtos.Validators
{
    public class CreateWaitlistDtoValidator : AbstractValidator<CreateWaitlistDto>
    {
        public CreateWaitlistDtoValidator()
        {
            Include(new WaitlistDtoValidator());
            RuleFor(p => p.AppUserId)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

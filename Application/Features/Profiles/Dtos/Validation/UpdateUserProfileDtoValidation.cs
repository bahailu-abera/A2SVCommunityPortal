using FluentValidation;


namespace Application.Features.Profiles.Dtos.Validations
{
    public class UpdateUserProfileDtoValidation : AbstractValidator<UpdateUserProfileDto>
    {
        public UpdateUserProfileDtoValidation()
        {
            Include(new FileContentValidation());

            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required")
                .MinimumLength(2)
                .WithMessage("Full name must be at least 2 characters long");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("Email is not valid");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required")
                .Matches(@"^\+?\d{10,12}$")
                .WithMessage("Phone number is not valid");

            RuleFor(x => x.CodeforcesHandle)
                .NotEmpty()
                .WithMessage("Codeforces handle is required")
                .Matches(@"^[a-zA-Z0-9_]{3,24}$")
                .WithMessage("Codeforces handle is not valid");

            RuleFor(x => x.TelegramUsername)
                .NotEmpty()
                .WithMessage("Telegram handle is required")
                .Matches(@"^[a-zA-Z0-9_]{3,24}$")
                .WithMessage("Telegram handle is not valid");
        }
    }
}

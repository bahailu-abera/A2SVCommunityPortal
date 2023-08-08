using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Auth.Dtos.Validators
{
    public class RegisterUserDtoValidator : AbstractValidator<RegisterUserDto>
    {
        public RegisterUserDtoValidator(IUnitOfWork unitOfWork)
        {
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
                .WithMessage("Codeforces handle is not valid")
                .MustAsync(
                    async (codeforces, cancellationToken) =>
                    {
                        return !await unitOfWork.UserProfileRepository.CheckExistingCodeforceAccountAsync(
                            codeforces
                        );
                    }
                )
                .WithMessage("Codeforces username already exists");

            RuleFor(x => x.TelegramUsername)
                .NotEmpty()
                .WithMessage("Telegram handle is required")
                .Matches(@"^[a-zA-Z0-9_]{3,24}$")
                .WithMessage("Telegram handle is not valid");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required")
                .MinimumLength(6)
                .WithMessage("Password must be at least 6 characters long")
                .MaximumLength(20)
                .WithMessage("Password must not exceed 20 characters");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Confirm password is required")
                .Equal(x => x.Password)
                .WithMessage("Confirm password does not match");
        }
    }
}

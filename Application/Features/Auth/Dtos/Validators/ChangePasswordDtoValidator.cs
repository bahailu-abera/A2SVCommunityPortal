using FluentValidation;

namespace Application.Features.Auth.Dtos.Validators
{
    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("{PropertyName} is required");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .MinimumLength(6)
                .WithMessage("{PropertyName} must be at least 6 characters long")
                .MaximumLength(20)
                .WithMessage("{PropertyName} must not exceed 20 characters");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .Equal(x => x.Password)
                .WithMessage("{PropertyName} does not match");
        }
    }
}

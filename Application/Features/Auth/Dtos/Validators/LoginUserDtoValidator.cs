using FluentValidation;

namespace Application.Features.Auth.Dtos.Validators
{
    public class LoginUserDtoValidator : AbstractValidator<LoginUserDto>
    {
        public LoginUserDtoValidator()
        {
            RuleFor(dto => dto.Email).NotEmpty().WithMessage("Email is required.");

            RuleFor(dto => dto.Password).NotEmpty().WithMessage("Password is required.");
        }
    }
}

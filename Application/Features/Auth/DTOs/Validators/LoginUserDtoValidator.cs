using FluentValidation;

namespace Application.Features.Auth.DTOs.Validators;

public class LoginUserDtoValidator : AbstractValidator<LoginUserDto>
{
    public LoginUserDtoValidator()
    {
        RuleFor(dto => dto.Email).NotEmpty().WithMessage("UserNameOrEmail is required.");
    }
}
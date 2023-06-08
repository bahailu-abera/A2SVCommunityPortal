
using Application.Features.ApplicationEntity.Dto;
using FluentValidation;
using Domain.Common;

public class IApplicationDtoValidator : AbstractValidator<IApplicationDto>
{
    public IApplicationDtoValidator()
    {
        RuleFor(p => p.Status)
            .NotEmpty().WithMessage("{PropertyName} is required.")
                .Must(BeValidApplicationStatus)
                .WithMessage("Invalid application status");
    }
    private bool BeValidApplicationStatus(string status)
    {
        return Enum.IsDefined(typeof(ApplicationStatus), status);
    }



}
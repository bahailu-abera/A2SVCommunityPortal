
using Application.Features.ApplicationEntity.Dto;
using Domain.Common;
using FluentValidation;

public class IApplicationDtoValidator : AbstractValidator<IApplicationDto>
{
    public IApplicationDtoValidator()
    {
        RuleFor(p => p.Status)
            .NotEmpty().WithMessage("{PropertyName} is required.")
            .Must(BeAValidApplicationStatus).WithMessage("{PropertyName} is not a valid application status.");
    }

    private bool BeAValidApplicationStatus(string status)
    {
        if (!Enum.TryParse<ApplicationStatus>(status, out var _))
        {
            throw new ValidationException($"{status} is not a valid application status.");
        }
        return true;


    }
}
using Domain.Common;
using FluentValidation;

namespace Application.Features.ApplicationEntities.Dtos.Validators
{
    public class ApplicationDtoValidator : AbstractValidator<IApplicationDto>
    {
        public ApplicationDtoValidator()
        {
            RuleFor(p => p.Status)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .Must((status) => BeValidApplicationStatus(status))
                .WithMessage("Invalid application status");
        }

        private static bool BeValidApplicationStatus(string status)
        {
            return Enum.IsDefined(typeof(ApplicationStatus), status);
        }
    }
}

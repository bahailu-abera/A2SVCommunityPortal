using Domain.Common;

using FluentValidation;

namespace Application.Features.Waitlists.Dtos.Validators
{
    public class WaitlistDtoValidator : AbstractValidator<IWaitlistDto>
    {
        public WaitlistDtoValidator()
        {
            RuleFor(p => p.Status)
                .NotEmpty()
                .WithMessage("{PropertyName} is required.")
                .Must(BeValidApplicationStatus)
                .WithMessage("Invalid application status");
        }

        private bool BeValidApplicationStatus(WaitlistStatus status)
        {
            return Enum.IsDefined(typeof(WaitlistStatus), status);
        }
    }
}

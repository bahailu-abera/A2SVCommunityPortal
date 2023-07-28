using Domain.Common;

using FluentValidation;

namespace Application.Features.Waitlists.Dto.Validators
{
    public class IWaitlistDtoValidator : AbstractValidator<IWaitlistDto>
    {
        public IWaitlistDtoValidator()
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

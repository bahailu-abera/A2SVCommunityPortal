using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Common;
using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class IWaitlistDtoValidator : AbstractValidator<IWaitlistDto>
    {
        public IWaitlistDtoValidator()
        {
            RuleFor(p => p.Status)
                 .NotEmpty().WithMessage("{PropertyName} is required.")
                     .Must(BeValidApplicationStatus)
                     .WithMessage("Invalid application status");
        }
        private bool BeValidApplicationStatus(string status)
        {
            return Enum.IsDefined(typeof(WaitlistStatus), status);
        }

    }
}
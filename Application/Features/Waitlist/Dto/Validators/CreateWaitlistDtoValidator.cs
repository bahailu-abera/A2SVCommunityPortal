using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class CreateWaitlistDtoValidator : AbstractValidator<CreateWaitlistDto>
    {
        public CreateWaitlistDtoValidator()
        {
            Include(new IWaitlistDtoValidator());

        }

    }
}
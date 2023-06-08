using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class IWaitlistDtoValidator : AbstractValidator<IWaitlistDto>
    {
        public IWaitlistDtoValidator()
        {
            // implement validation here 
        }

    }
}
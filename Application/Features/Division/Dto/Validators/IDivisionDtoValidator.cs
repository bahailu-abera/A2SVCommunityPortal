using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Groups.Dto;
using FluentValidation;

namespace Application.Features.Divisions.Dto.Validators
{
    public class IDivisionDtoValidator : AbstractValidator<IDivisionDto>
    {
        public IDivisionDtoValidator()
        {
            RuleFor(p => p.Level)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

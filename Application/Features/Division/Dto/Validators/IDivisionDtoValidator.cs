using Application.Features.Groups.Dto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

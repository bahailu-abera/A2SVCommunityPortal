using Application.Features.Groups.Dto.Validators;
using FluentValidation;

namespace Application.Features.Divisions.Dto.Validators
{
    public class CreateDivisionDtoValidator : AbstractValidator<CreateDivisionDto>
    {
        public CreateDivisionDtoValidator() 
        {
            Include(new IDivisionDtoValidator());
        }
    }
}

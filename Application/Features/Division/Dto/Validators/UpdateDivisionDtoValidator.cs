using FluentValidation;
using Application.Features.Groups.Dto.Validators;


namespace Application.Features.Divisions.Dto.Validators
{
    public class UpdateDivisionDtoValidator : AbstractValidator<UpdateDivisionDto>
    {
        public UpdateDivisionDtoValidator() 
        {
            Include(new IDivisionDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

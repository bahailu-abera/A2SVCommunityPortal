using FluentValidation;

namespace Application.Features.Divisions.Dtos.Validators
{
    public class UpdateDivisionDtoValidator : AbstractValidator<UpdateDivisionDto>
    {
        public UpdateDivisionDtoValidator()
        {
            Include(new DivisionDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

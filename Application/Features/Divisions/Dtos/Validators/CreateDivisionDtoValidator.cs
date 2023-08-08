using FluentValidation;

namespace Application.Features.Divisions.Dtos.Validators
{
    public class CreateDivisionDtoValidator : AbstractValidator<CreateDivisionDto>
    {
        public CreateDivisionDtoValidator()
        {
            Include(new DivisionDtoValidator());
        }
    }
}

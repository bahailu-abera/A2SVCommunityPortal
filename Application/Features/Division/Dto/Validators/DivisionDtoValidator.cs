using FluentValidation;

namespace Application.Features.Divisions.Dto.Validators
{
    public class DivisionDtoValidator : AbstractValidator<IDivisionDto>
    {
        public DivisionDtoValidator()
        {
            RuleFor(p => p.Level).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

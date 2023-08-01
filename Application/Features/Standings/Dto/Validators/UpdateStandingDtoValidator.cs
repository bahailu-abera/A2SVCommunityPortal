using FluentValidation;

namespace Application.Features.Standings.Dto.Validators
{
    public class UpdateStandingDtoValidator : AbstractValidator<UpdateStandingDto>
    {
        public UpdateStandingDtoValidator()
        {
            Include(new StandingDtoValidator());
            RuleFor(s => s.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

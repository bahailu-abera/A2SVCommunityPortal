using FluentValidation;

namespace Application.Features.Contests.Dtos.Validators
{
    public class UpdateContestDtoValidator : AbstractValidator<UpdateContestDto>
    {
        public UpdateContestDtoValidator()
        {
            Include(new ContestDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

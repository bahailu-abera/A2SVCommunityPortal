using FluentValidation;

namespace Application.Features.Contests.Dto.Validators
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

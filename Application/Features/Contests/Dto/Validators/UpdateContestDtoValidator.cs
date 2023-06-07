using FluentValidation;

namespace Application.Features.Contests.Dto.Validators
{
    public class UpdateContestDtoValidator : AbstractValidator<UpdateContestDto>
    {
        public UpdateContestDtoValidator()
        {
            Include(new IContestDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

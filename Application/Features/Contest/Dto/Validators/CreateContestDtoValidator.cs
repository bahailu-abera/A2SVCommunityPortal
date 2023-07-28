using FluentValidation;

namespace Application.Features.Contests.Dto.Validators
{
    public class CreateContestDtoValidator : AbstractValidator<CreateContestDto>
    {
        public CreateContestDtoValidator()
        {
            Include(new ContestDtoValidator());
        }
    }
}

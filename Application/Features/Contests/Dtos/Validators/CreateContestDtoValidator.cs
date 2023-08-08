using FluentValidation;

namespace Application.Features.Contests.Dtos.Validators
{
    public class CreateContestDtoValidator : AbstractValidator<CreateContestDto>
    {
        public CreateContestDtoValidator()
        {
            Include(new ContestDtoValidator());
        }
    }
}



using FluentValidation;

namespace Application.Features.Standings.Dto.Validators
{
    public class CreateStandingDtoValidator : AbstractValidator<CreateStandingDto>
    {
        public CreateStandingDtoValidator()
        {
            Include(new IStandingDtoValidator());
        }
    }

}
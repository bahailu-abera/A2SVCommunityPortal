using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class CreateWaitlistDtoValidator : AbstractValidator<CreateWaitlistDto>
    {
        public CreateWaitlistDtoValidator()
        {
            Include(new IWaitlistDtoValidator());

        }

    }
}
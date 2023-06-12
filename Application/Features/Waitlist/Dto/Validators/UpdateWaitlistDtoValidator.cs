using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class UpdateWaitlistDtoValidator : AbstractValidator<UpdateWaitlistDto>
    {
        public UpdateWaitlistDtoValidator()
        {
            Include(new IWaitlistDtoValidator());
        }

    }
}
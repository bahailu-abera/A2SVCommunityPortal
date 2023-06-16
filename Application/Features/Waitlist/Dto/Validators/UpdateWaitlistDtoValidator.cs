using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class UpdateWaitlistDtoValidator : AbstractValidator<UpdateWaitlistDto>
    {
        public UpdateWaitlistDtoValidator()
        {
            Include(new IWaitlistDtoValidator());
            RuleFor(p => p.Id)
              .NotEmpty().WithMessage("{PropertyName} is required.")
              .NotNull();
        }

    }
}
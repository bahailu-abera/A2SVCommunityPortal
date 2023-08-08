using FluentValidation;

namespace Application.Features.Waitlists.Dtos.Validators
{
    public class UpdateWaitlistDtoValidator : AbstractValidator<UpdateWaitlistDto>
    {
        public UpdateWaitlistDtoValidator()
        {
            Include(new WaitlistDtoValidator());
            RuleFor(p => p.Id).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

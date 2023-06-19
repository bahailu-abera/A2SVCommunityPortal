using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Waitlist.Dto.Validators
{
    public class CreateWaitlistDtoValidator : AbstractValidator<CreateWaitlistDto>
    {
        public CreateWaitlistDtoValidator(IUnitOfWork unitOfWork)
        {
            // Include(new IWaitlistDtoValidator());
            RuleFor(p => p.UserId)
              .NotEmpty().WithMessage("{PropertyName} is required.")
              .NotNull();

        }
    }
}
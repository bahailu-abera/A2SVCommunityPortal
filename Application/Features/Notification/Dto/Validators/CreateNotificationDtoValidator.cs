using Application.Features.Notifications.Dto;
using FluentValidation;

namespace Application.Features.Notifications.Dto.Validators
{
    public class CreateNotificationDtoValidator : AbstractValidator<CreateNotificationDto>
    {


        public CreateNotificationDtoValidator()
        {
            Include(new INotificationDtoValidator());
            RuleFor(p => p.UserId)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }

}

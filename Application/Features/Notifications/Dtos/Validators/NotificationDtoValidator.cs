using FluentValidation;

namespace Application.Features.Notifications.Dtos.Validators
{
    public class NotificationDtoValidator : AbstractValidator<INotificationDto>
    {
        public NotificationDtoValidator()
        {
            RuleFor(p => p.Content).NotEmpty().WithMessage("{PropertyName} is required.");

            RuleFor(p => p.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

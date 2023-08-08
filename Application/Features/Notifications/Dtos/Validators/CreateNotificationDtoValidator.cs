using FluentValidation;

namespace Application.Features.Notifications.Dtos.Validators
{
    public class CreateNotificationDtoValidator : AbstractValidator<CreateNotificationDto>
    {
        public CreateNotificationDtoValidator()
        {
            Include(new NotificationDtoValidator());
            RuleFor(p => p.UserId).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

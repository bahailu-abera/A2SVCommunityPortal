using FluentValidation;

namespace Application.Features.Notifications.Dto.Validators
{
    public class UpdateNotificationDtoValidator : AbstractValidator<UpdateNotificationDto>
    {
        public UpdateNotificationDtoValidator()
        {
            Include(new NotificationDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

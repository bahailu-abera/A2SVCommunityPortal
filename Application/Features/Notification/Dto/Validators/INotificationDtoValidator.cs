using FluentValidation;

namespace Application.Features.Notifications.Dto.Validators
{
    public class INotificationDtoValidator : AbstractValidator<INotificationDto>
    {
        public INotificationDtoValidator()
        {
            RuleFor(p => p.Content)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.NotifyTime)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

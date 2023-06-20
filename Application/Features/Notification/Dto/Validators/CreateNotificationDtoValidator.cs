using FluentValidation;

namespace Application.Features.Notification.Dto.Validators
{
    public class CreateNotificationDtoValidator : AbstractValidator<CreateNotificationDto>
    {


        public CreateNotificationDtoValidator()
        {
            // Include(new INotificationDtoValidator());
        }
    }

}

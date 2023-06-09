using FluentValidation;

namespace Application.Features.Notifications.Dto.Validators
{
    public class CreateNotificationDtoValidator : AbstractValidator<CreateNotificationDto>
    {


        public CreateNotificationDtoValidator()
        {
            Include(new INotificationDtoValidator());
        }
    }

}

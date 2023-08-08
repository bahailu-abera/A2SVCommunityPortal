using FluentValidation;

namespace Application.Features.Announcements.Dtos.Validators
{
    public class CreateAnnouncementDtoValidator : AbstractValidator<CreateAnnouncementDto>
    {
        public CreateAnnouncementDtoValidator()
        {
            Include(new AnnouncementDtoValidator());
        }
    }
}

using FluentValidation;

namespace Application.Features.Announcements.Dto.Validators
{
    public class CreateAnnouncementDtoValidator : AbstractValidator<CreateAnnouncementDto>
    {
        public CreateAnnouncementDtoValidator()
        {
            Include(new AnnouncementDtoValidator());
        }
    }
}

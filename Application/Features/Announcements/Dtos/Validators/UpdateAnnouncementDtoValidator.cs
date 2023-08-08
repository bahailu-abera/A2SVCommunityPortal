using FluentValidation;

namespace Application.Features.Announcements.Dtos.Validators
{
    public class UpdateAnnouncementDtoValidator : AbstractValidator<UpdateAnnouncementDto>
    {
        public UpdateAnnouncementDtoValidator()
        {
            Include(new AnnouncementDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

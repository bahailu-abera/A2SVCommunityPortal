using FluentValidation;


namespace Application.Features.Announcements.Dtos.Validators
{
    public class AnnouncementDtoValidator : AbstractValidator<IAnnouncementDto>
    {
        public AnnouncementDtoValidator()
        {
            RuleFor(p => p.Title)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Description)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

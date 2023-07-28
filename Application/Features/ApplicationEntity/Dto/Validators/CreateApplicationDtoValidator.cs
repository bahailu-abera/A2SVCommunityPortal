using FluentValidation;

namespace Application.Features.ApplicationEntities.Dto.Validators
{
    public class CreateApplicationDtoValidator : AbstractValidator<CreateApplicationDto>
    {
        public CreateApplicationDtoValidator()
        {
            Include(new ApplicationDtoValidator());
        }
    }
}

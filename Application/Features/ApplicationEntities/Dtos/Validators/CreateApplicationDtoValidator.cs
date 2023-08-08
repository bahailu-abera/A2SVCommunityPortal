using FluentValidation;

namespace Application.Features.ApplicationEntities.Dtos.Validators
{
    public class CreateApplicationDtoValidator : AbstractValidator<CreateApplicationDto>
    {
        public CreateApplicationDtoValidator()
        {
            Include(new ApplicationDtoValidator());
        }
    }
}

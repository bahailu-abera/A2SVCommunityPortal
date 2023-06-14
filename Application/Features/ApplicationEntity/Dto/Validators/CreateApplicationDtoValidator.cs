using FluentValidation;

namespace Application.Features.ApplicationEntity.Dto.Validators
{
    public class CreateApplicationDtoValidator : AbstractValidator<CreateApplicationDto>
    {
        public CreateApplicationDtoValidator()
        {
            Include(new IApplicationDtoValidator());

        }
    }
}
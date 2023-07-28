using FluentValidation;

namespace Application.Features.ApplicationEntities.Dto.Validators
{
    public class UpdateApplicationDtoValidator : AbstractValidator<UpdateApplicationDto>
    {
        public UpdateApplicationDtoValidator()
        {
            Include(new ApplicationDtoValidator());
            RuleFor(p => p.Id).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

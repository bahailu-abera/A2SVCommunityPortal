using FluentValidation;

namespace Application.Features.Resources.Dtos.Validations
{
    public class UpdateResourceValidator : AbstractValidator<UpdateResourceDto>
    {
        public UpdateResourceValidator()
        {
            RuleFor(r => r.Id).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
            RuleFor(r => r.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(r => r.Content).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(r => r.TopicId).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

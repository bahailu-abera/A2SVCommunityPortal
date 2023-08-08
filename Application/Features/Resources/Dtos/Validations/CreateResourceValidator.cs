using FluentValidation;

namespace Application.Features.Resources.Dtos.Validations
{
    public class CreateResourceValidator : AbstractValidator<CreateResourceDto>
    {
        public CreateResourceValidator()
        {
            RuleFor(r => r.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(r => r.Content).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(r => r.TopicId).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

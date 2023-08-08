using FluentValidation;

namespace Application.Features.Resources.Dtos.Validations
{
    public class CreateResourceTopicValidator : AbstractValidator<CreateTopicDto>
    {
        public CreateResourceTopicValidator()
        {
            RuleFor(r => r.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

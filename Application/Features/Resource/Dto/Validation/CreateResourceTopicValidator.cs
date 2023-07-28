using FluentValidation;

namespace Application.Features.Resource.Dto.Validation
{
    public class CreateResourceTopicValidator : AbstractValidator<CreateTopicDto>
    {
        public CreateResourceTopicValidator()
        {
            RuleFor(r => r.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

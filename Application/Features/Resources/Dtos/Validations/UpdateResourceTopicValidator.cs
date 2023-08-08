using FluentValidation;

namespace Application.Features.Resources.Dtos.Validations
{
    public class UpdateResourceTopicValidator : AbstractValidator<UpdateResourceTopicDto>
    {
        public UpdateResourceTopicValidator()
        {
            RuleFor(r => r.Title).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();

            RuleFor(r => r.Id).NotEmpty().WithMessage("{PropertyName} is required.").NotNull();
        }
    }
}

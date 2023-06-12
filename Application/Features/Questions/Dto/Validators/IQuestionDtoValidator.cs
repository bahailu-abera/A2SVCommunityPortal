
using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class IQuestionDtoValidator : AbstractValidator<IQuestionDto>
    {
        public IQuestionDtoValidator()
        {
            RuleFor(q => q.Name)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .NotNull();
        }

    }
}
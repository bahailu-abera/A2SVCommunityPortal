
using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class UpdateQuestionDtoValidator : AbstractValidator<UpdateQuestionDto>
    {
        public UpdateQuestionDtoValidator()
        {
            Include(new IQuestionDtoValidator());
            RuleFor(q => q.Id).NotNull().WithMessage("{PropertyName} is required");

        }
    }

}
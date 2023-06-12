
using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class CreateQuestionDtoValidator : AbstractValidator<CreateQuestionDto>
    {
        public CreateQuestionDtoValidator()
        {
            Include(new IQuestionDtoValidator());
        }
    }

}
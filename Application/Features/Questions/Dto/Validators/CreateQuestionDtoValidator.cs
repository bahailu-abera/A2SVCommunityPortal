using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class CreateQuestionDtoValidator : AbstractValidator<CreateQuestionDto>
    {
        public CreateQuestionDtoValidator(IUnitOfWork unitOfWork)
        {
            Include(new QuestionDtoValidator(unitOfWork));
        }
    }
}

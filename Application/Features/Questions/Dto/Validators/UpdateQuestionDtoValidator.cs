using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class UpdateQuestionDtoValidator : AbstractValidator<UpdateQuestionDto>
    {
        public UpdateQuestionDtoValidator(IUnitOfWork unitOfWork)
        {
            Include(new QuestionDtoValidator(unitOfWork));

            RuleFor(q => q.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

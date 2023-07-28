using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class CreateQuestionDtoValidator : AbstractValidator<CreateQuestionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateQuestionDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            Include(new IQuestionDtoValidator(_unitOfWork));
        }
    }
}

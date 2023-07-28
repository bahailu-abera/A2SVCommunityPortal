using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class UpdateQuestionDtoValidator : AbstractValidator<UpdateQuestionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateQuestionDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            Include(new IQuestionDtoValidator(_unitOfWork));
            RuleFor(q => q.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

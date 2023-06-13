
using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Questions.Dto.Validators
{
    public class IQuestionDtoValidator : AbstractValidator<IQuestionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public IQuestionDtoValidator(IUnitOfWork unitOfWork )
        {
            _unitOfWork = unitOfWork;
            RuleFor(q => q.Name)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .NotNull();

            RuleFor(q => q.ContestId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required")
                .MustAsync(async (Id, c) => await _unitOfWork.ContestsRepo.Exists(Id))
                .WithMessage("Contest with Id {PropertyValue} does not exist");
        }

    }
}
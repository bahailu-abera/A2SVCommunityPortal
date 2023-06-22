using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Submissions.Dto.Validators
{
    public class ISubmissionDtoValidator : AbstractValidator<ISubmissionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ISubmissionDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(p => p.ContestId)
                .NotEmpty().NotNull().WithMessage("{PropertyName} is required.")
                .MustAsync(async (Id, C) => await _unitOfWork.ContestsRepo.Exists(Id))
                .WithMessage("{Property Name} not found");

            RuleFor(p => p.AppUserId)
                .NotEmpty().NotNull().WithMessage("{PropertyName} is required.")
                .MustAsync(async (Id, C ) => await _unitOfWork.UserManager.FindByIdAsync(Id) != null)
                .WithMessage("{Property Name} not found"); 

            RuleFor(p => p.QuestionId)
                .NotEmpty().NotNull().WithMessage("{PropertyName} is required.")
                .MustAsync(async (Id, C) => await _unitOfWork.QuestionsRepo.Exists(Id))
                .WithMessage("{Property Name} not found");

            RuleFor(p => p.Link)
                .NotEmpty().NotNull()
                .WithMessage("{PropertyName} is required.");

            RuleFor(p => p.When)
                .NotEmpty().NotNull()
                .WithMessage("{PropertyName} is required.");

            RuleFor(p => p.Verdict)
                .NotEmpty().NotNull()
                .WithMessage("{PropertyName} is required.");
        }
    }
}

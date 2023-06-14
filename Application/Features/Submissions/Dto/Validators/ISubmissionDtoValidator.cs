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
                .NotEmpty().NotNull().WithMessage("{PropertyName} is required.");
                /*.MustAsync(async (Id, C) => await _unitOfWork.ContestsRepo.Exists(Id))
                .WithMessage("{Property Name} not found");*/

            RuleFor(p => p.UserId)
                .NotEmpty().NotNull().WithMessage("{PropertyName} is required.");
                /*.MustAsync(async (Id, C ) => await _unitOfWork.UserManager.Exists(Id))
                .WithMessage("{Property Name} not found"); */
            
            RuleFor(p => p.ProblemId)
                .NotEmpty().NotNull().WithMessage("{PropertyName} is required.");
                /*.MustAsync(async (Id, C ) => await _unitOfWork.ProblemRepo.Exists(Id))
                .WithMessage("{Property Name} not found");*/
                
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

using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Submissions.Dto.Validators
{
    public class UpdateSubmissionDtoValidator : AbstractValidator<UpdateSubmissionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSubmissionDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            Include(new ISubmissionDtoValidator(_unitOfWork));

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

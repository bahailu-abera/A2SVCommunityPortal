using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Submissions.Dto.Validators
{
    public class UpdateSubmissionDtoValidator : AbstractValidator<UpdateSubmissionDto>
    {
        public UpdateSubmissionDtoValidator(IUnitOfWork unitOfWork)
        {
            Include(new SubmissionDtoValidator(unitOfWork));

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

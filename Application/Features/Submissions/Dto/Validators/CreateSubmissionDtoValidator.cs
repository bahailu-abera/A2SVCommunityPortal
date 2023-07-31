using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Submissions.Dto.Validators
{
    public class CreateSubmissionDtoValidator : AbstractValidator<CreateSubmissionDto>
    {
        public CreateSubmissionDtoValidator(IUnitOfWork unitOfWork)
        {
            Include(new SubmissionDtoValidator(unitOfWork));
        }
    }
}

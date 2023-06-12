using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Submissions.Dto.Validators
{
    public class CreateSubmissionDtoValidator : AbstractValidator<CreateSubmissionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateSubmissionDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            Include(new ISubmissionDtoValidator(_unitOfWork));
        }
    }

}

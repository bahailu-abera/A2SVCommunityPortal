using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Groups.Dtos.Validators
{
    public class AutoFillMembersDtoValidator : AbstractValidator<AutoFillMembersDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AutoFillMembersDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            Include(new AddToGroupDtoValidator(_unitOfWork));

            RuleFor(p => p)
                .MustAsync(
                    async (p, token) => await _unitOfWork.WaitlistRepository.GetNumberOfPendingWaitlist() > 0)
                .WithMessage("No User in waitlist");
        }
    }
}

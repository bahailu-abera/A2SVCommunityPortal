using Application.Contracts.Persistence;
using Application.Features.Profiles.Dto;
using FluentValidation;


namespace Application.Features.Profiles.Dtos.Validations
{
    public class ApplicationValidation : AbstractValidator<ApplyDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationValidation(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(p => p.UserId)
                .Cascade(CascadeMode.Stop)
                .MustAsync(async (id, token) => await _unitOfWork.UserProfileRepository.DoesUserProfileCompleteAsync(id))
                .WithMessage("Your Profile is not complete")
                .MustAsync(async (id, token) => await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(id) != null)
                .WithMessage("You have been applied before :)")
                .MustAsync(async (id, token) => (await _unitOfWork.StandingsRepository.GetStandingsByUserId(id)).Count >= 2)
                .WithMessage("You need to attend at least two contests");
        }
    }
}

using Application.Contracts.Persistence;
using Application.Features.Contests.Command;

using FluentValidation;

namespace Application.Features.Contests.Dto.Validators
{
    public class FillContestDataCommandValidator : AbstractValidator<FillContestDataCommand>
    {
        public FillContestDataCommandValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(p => p.Id)
                .MustAsync(async (id, token) => await unitOfWork.ContestsRepository.Exists(id))
                .WithMessage("Contest doesn't exist");
        }
    }
}

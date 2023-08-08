using Application.Contracts.Persistence;
using Application.Features.Contests.Commands;

using FluentValidation;

namespace Application.Features.Contests.Dtos.Validators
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

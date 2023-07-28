using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Group.Dto.Validators
{
    public class AutoFillMembersDtoValidator : AbstractValidator<AutoFillMembersDto>
    {
        public AutoFillMembersDtoValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(p => p.Id)
                .MustAsync(async (id, token) => await unitOfWork.GroupRepository.Exists(id))
                .WithMessage("Group doesn't exist");

            RuleFor(p => p.Id)
                .MustAsync(
                    async (id, _) =>
                    {
                        if (await unitOfWork.GroupRepository.Exists(id))
                        {
                            return true;
                        }

                        var group = await unitOfWork.GroupRepository.GetByIdAsync(id);
                        return group.MembersCount < group.Capacity;
                    }
                )
                .WithMessage("Group is full");

            RuleFor(p => p)
                .MustAsync(
                    async (p, token) =>
                        (
                            await unitOfWork.WaitlistRepository.GetAllPendingUsers(1, 1, "")
                        ).TotalCount > 0
                )
                .WithMessage("No User in waitlist");
        }
    }
}

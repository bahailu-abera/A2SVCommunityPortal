using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Group.Dto.Validators;

public class AddMembersDtoValidator : AbstractValidator<AddMembersDto>
{
    public AddMembersDtoValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(p => p.GroupId)
            .NotNull()
            .MustAsync(async (id, token) => await unitOfWork.GroupRepo.Exists(id))
            .WithMessage("Group doesn't exist");

        RuleFor(p => p.Members)
            .NotNull()
            .NotEmpty()
            .MustAsync(async (members, token) =>
            {
                foreach (var member in members)
                    if (await unitOfWork.UserProfileRepository.GetByUserIdAsync(member) == null)
                        return false;
                return true;
            })
            .WithMessage("Some Users don't exist");

        RuleFor(p => p)
            .MustAsync(async (p, token) =>
            {
                var group = await unitOfWork.GroupRepo.GetByIdAsync(p.GroupId);
                if (group == null)
                    return true;
                return group.Capacity - group.MembersCount >= p.Members.Count;
            })
            .WithMessage("No enough space");
    }
}
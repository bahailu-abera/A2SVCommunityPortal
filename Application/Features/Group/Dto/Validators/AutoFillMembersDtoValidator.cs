using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Group.Dto.Validators;

public class AutoFillMembersDtoValidator : AbstractValidator<AutoFillMembersDto>
{
    public AutoFillMembersDtoValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(p => p.GroupId)
            .MustAsync(async (id, token) => await unitOfWork.GroupRepo.Exists(id))
            .WithMessage("Group doesn't exist");
    }
}
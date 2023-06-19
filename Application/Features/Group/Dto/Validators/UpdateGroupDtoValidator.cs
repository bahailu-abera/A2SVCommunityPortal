using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Group.Dto.Validators
{
    public class UpdateGroupDtoValidator : AbstractValidator<UpdateGroupDto>
    {
        public UpdateGroupDtoValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(p => p.Id)
                .NotNull()
                .WithMessage("{PropertyName} is required")
                .MustAsync(async (id, token) => await unitOfWork.GroupRepo.Exists(id))
                .WithMessage("Group doesn't exist");

            RuleFor(p => p.DivisionId)
                .NotNull()
                .WithMessage("{PropertyName} is required")
                .MustAsync(async (id, token) => await unitOfWork.DivisionsRepo.Exists(id))
                .WithMessage("Division doesn't exist");
        }
    }
}

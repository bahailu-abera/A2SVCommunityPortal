using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Groups.Dtos.Validators
{
    public class UpdateGroupDtoValidator : AbstractValidator<UpdateGroupDto>
    {
        public UpdateGroupDtoValidator(IUnitOfWork unitOfWork)
        {
            Include(new GroupDtoValidator(unitOfWork));

            RuleFor(p => p.Id)
                .NotNull()
                .WithMessage("{PropertyName} is required")
                .MustAsync(async (id, token) => await unitOfWork.GroupRepository.Exists(id))
                .WithMessage("Group doesn't exist");
        }
    }
}

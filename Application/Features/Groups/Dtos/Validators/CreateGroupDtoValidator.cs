using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Groups.Dtos.Validators
{
    public class CreateGroupDtoValidator : AbstractValidator<CreateGroupDto>
    {
        public CreateGroupDtoValidator(IUnitOfWork unitOfWork)
        {
            Include(new GroupDtoValidator(unitOfWork));

            RuleFor(p => p.Capacity).GreaterThan(0).WithMessage("Capacity must be positive");

            RuleFor(p => p.TelegramLink).NotNull().NotEmpty();
        }
    }
}

using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Group.Dto.Validators
{
    public class CreateGroupDtoValidator : AbstractValidator<CreateGroupDto>
    {
        public CreateGroupDtoValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(p => p.Capacity).GreaterThan(0).WithMessage("Capacity must be positive");
            RuleFor(p => p.Name).NotNull().NotEmpty();
            RuleFor(p => p.TelegramLink).NotNull().NotEmpty();
            RuleFor(p => p.DivisionId)
                .MustAsync(async (div, token) => await unitOfWork.DivisionsRepository.Exists(div))
                .WithMessage("Division doesn't exist");
        }
    }
}

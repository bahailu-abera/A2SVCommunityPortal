#nullable enable
using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Groups.Dto.Validators
{
    public class AddToGroupDtoValidator : AbstractValidator<IAddToGroupDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddToGroupDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(p => p.GroupId)
                .NotNull()
                .MustAsync(async (id, token) => await _unitOfWork.GroupRepository.Exists(id))
                .WithMessage("Group doesn't exist");
        }
    }
}

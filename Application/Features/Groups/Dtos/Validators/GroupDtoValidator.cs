using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Groups.Dtos.Validators
{
    public class GroupDtoValidator : AbstractValidator<IGroupDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GroupDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(p => p.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage("{PropertyName} is required.")
                .MustAsync(async (name, _) => await _unitOfWork.GroupRepository
                                                             .GetGroupByNameAsync(name) == null);

            RuleFor(p => p.DivisionId)
               .NotNull()
               .WithMessage("{PropertyName} is required")
               .MustAsync(async (id, token) => await _unitOfWork.DivisionsRepository.Exists(id))
               .WithMessage("Division doesn't exist");
        }
    }
}

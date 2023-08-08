using Application.Contracts.Persistence;
using Application.Features.Groups.Commands;

using FluentValidation;

namespace Application.Features.Groups.Dtos.Validators
{
    public class DeleteGroupCommandValidator : AbstractValidator<DeleteGroupCommand>
    {
        public DeleteGroupCommandValidator(IUnitOfWork unitOfWork)
        {
            RuleFor(p => p.Id)
                .MustAsync(async (id, token) => await unitOfWork.GroupRepository.Exists(id))
                .WithMessage("Group doesn't exist");
        }
    }
}

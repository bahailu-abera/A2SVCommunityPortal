#nullable enable
using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Groups.Dto.Validators
{
    public class AddMembersDtoValidator : AbstractValidator<AddMembersDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddMembersDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

             RuleFor(p => p.GroupId)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .MustAsync(async (id, token) => await _unitOfWork.GroupRepository.Exists(id))
                .WithMessage("Group doesn't exist")
                .MustAsync(async (p, groupId, token) => await CheckCapacity(groupId, p.Members.Count))
                .WithMessage("No enough space");

            RuleFor(p => p.Members)
                .NotNull()
                .NotEmpty()
                .MustAsync(async (members, token) => await CheckMembersExistance(members))
                .WithMessage("Some Users don't exist");
        }

        public async Task<bool> CheckMembersExistance(List<string> members)
        {
            var tasks = members.Select((member) => _unitOfWork.UserProfileRepository.Exists(member));

            bool[] results = await Task.WhenAll(tasks);

            var lst  = results.ToList();

            return lst.TrueForAll(result => result);
        }

        public async Task<bool> CheckCapacity(long id, int required)
        {
            var group = await _unitOfWork.GroupRepository.GetByIdAsync(id);

            return group.Capacity - group.MembersCount >= required;
        }
    }
}

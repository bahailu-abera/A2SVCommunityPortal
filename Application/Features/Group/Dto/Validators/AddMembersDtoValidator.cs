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

            Include(new AddToGroupDtoValidator(_unitOfWork));

            RuleFor(p => p)
                .MustAsync(
                    async (p, token) => await CheckCapacity(p.GroupId, p.Members.Count))
                .WithMessage("No enough space");

            RuleFor(p => p.Members)
                .NotNull()
                .NotEmpty()
                .MustAsync(async (members, token) => await CheckMembersExistance(members))
                .WithMessage("Some Users don't exist");
        }

        public async Task<bool> CheckMembersExistance(List<string> members)
        {
            var tasks = members.Select(_unitOfWork.UserProfileRepository.Exists);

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

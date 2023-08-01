using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dto;
using Application.Features.Groups.Dto.Validators;

using Domain.Common;

using MediatR;

namespace Application.Features.Groups.Command
{
    public class AddMembersCommand : IRequest<CommonResponse<Unit>>
    {
        public AddMembersDto AddMembersDto { get; set; }
    }

    public class AddMembersCommandHandler : AddMembersCommandHandlerBase, IRequestHandler<AddMembersCommand, CommonResponse<Unit>>
    {
        public AddMembersCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<CommonResponse<Unit>> Handle(
            AddMembersCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new AddMembersDtoValidator(_unitOfWork);

            var validationResult = await validator.ValidateAsync(
                request.AddMembersDto,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var group = await _unitOfWork.GroupRepository.GetByIdAsync(
                request.AddMembersDto.GroupId
            );

            var usersId = request.AddMembersDto.Members;

            if (!await IsValidMembersAsync(usersId))
            {
                return CommonResponse<Unit>.Failure(
                    "This user has been added to a group or not in a waitlist"
                );
            }

            foreach (string userId in usersId)
            {
                await AssignGroupAsync(group.Id, userId);

                await UpdateWaitlistAsync(userId);

                await NotifyAsync(group, userId);
            }

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(new Unit());
        }

        public async Task<bool> IsValidMembersAsync(List<string> usersIdId)
        {
            foreach (string userId in usersIdId)
            {
                var waitlist = await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(userId);

                if (waitlist == null || waitlist.Status != WaitlistStatus.Pending)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

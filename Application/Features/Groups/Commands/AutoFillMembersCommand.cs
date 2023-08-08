using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dtos;
using Application.Features.Groups.Dtos.Validators;

using Domain.Common;

using MediatR;

namespace Application.Features.Groups.Commands
{
    public class AutoFillMembersCommand : IRequest<CommonResponse<Unit>>
    {
        public AutoFillMembersDto AutoFillMembersDto { get; set; }
    }

    public class AutoFillMembersCommandHandler
        : AddMembersCommandHandlerBase, IRequestHandler<AutoFillMembersCommand, CommonResponse<Unit>>
    {
        public AutoFillMembersCommandHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<CommonResponse<Unit>> Handle(
            AutoFillMembersCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new AutoFillMembersDtoValidator(_unitOfWork);

            var validationResult = await validator.ValidateAsync(
                request.AutoFillMembersDto,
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
                request.AutoFillMembersDto.GroupId
            );

            var usersId = (await _unitOfWork.WaitlistRepository.GetAllAsync())
                .Where(waitlist => waitlist.Status == WaitlistStatus.Pending)
                .OrderBy(waitlist => waitlist.DateCreated)
                .Take(group.Capacity - group.MembersCount)
                .Select(waitlist => waitlist.AppUserId)
                .ToList();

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
    }
}

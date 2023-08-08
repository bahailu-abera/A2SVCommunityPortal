using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Notifications.Commands
{
    public class DeleteNotificationCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteNotificationCommandHandler
        : IRequestHandler<DeleteNotificationCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteNotificationCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteNotificationCommand request,
            CancellationToken cancellationToken
        )
        {
            var notification = await _unitOfWork.NotificationRepository.GetByIdAsync(request.Id);

            if (notification == null)
            {
                return null;
            }

            _unitOfWork.NotificationRepository.DeleteAsync(notification);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

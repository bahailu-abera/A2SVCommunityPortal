using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Groups.Commands
{
    public class ReadAllNotificationsCommand : IRequest<CommonResponse<Unit>>
    {
        public string UserId { get; set; }
    }

    public class ReadAllNotificationsCommandHandler
        : IRequestHandler<ReadAllNotificationsCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReadAllNotificationsCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            ReadAllNotificationsCommand request,
            CancellationToken cancellationToken
        )
        {
            await _unitOfWork.NotificationRepository.MarkAsRead(request.UserId);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(new Unit());
        }
    }
}

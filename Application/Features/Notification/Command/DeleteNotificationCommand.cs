using Application.Common;
using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Notifications.Command
{
    public class DeleteNotificationCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }
    public class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteNotificationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = await _unitOfWork.NotificationRepo.GetByIdAsync(request.Id);
            if (notification == null) return null;

            _unitOfWork.NotificationRepo.DeleteAsync(notification);

            if (await _unitOfWork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

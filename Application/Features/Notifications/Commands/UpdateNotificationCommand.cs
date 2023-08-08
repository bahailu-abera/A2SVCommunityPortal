using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Dtos;
using Application.Features.Notifications.Dtos.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Notifications.Commands
{
    public class UpdateNotificationCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateNotificationDto Notification { get; set; }
    }

    public class UpdateNotificationCommandHandler
        : IRequestHandler<UpdateNotificationCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateNotificationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateNotificationCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateNotificationDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Notification,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var notification = await _unitOfWork.NotificationRepository.GetByIdAsync(
                request.Notification.Id
            );
            if (notification == null)
            {
                return null;
            }

            _mapper.Map(request.Notification, notification);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

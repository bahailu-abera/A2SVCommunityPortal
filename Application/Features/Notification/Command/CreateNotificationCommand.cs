using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notification.Dto;
using Application.Features.Notifications.Dto;
using Application.Features.Notifications.Dto.Validators;
using AutoMapper;
using MediatR;

namespace Application.Features.Notification.Command
{
    public class CreateNotificationCommand : IRequest<CommonResponse<long>>
    {
        public CreateNotificationDto Notification { get; set; }
    }

    public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateNotificationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            // var validator = new CreateNotificationDtoValidator();
            // var validationResult = await validator.ValidateAsync(request.Notification, cancellationToken);
            // if (!validationResult.IsValid) return CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);

            // var notification = _mapper.Map<Domain.Notification>(request.Notification);
            // await _unitOfWork.NotificationRepo.AddAsync(notification);

            var notification = new Domain.Notification()
            {
                Title = request.Notification.Title,
                Content = request.Notification.Content,
                UserId = request.Notification.UserId
            };
            await _unitOfWork.NotificationRepo.AddAsync(notification);
            
            if (await _unitOfWork.SaveAsync() == 0)
                return CommonResponse<long>.Failure("Error while saving changes");

            return CommonResponse<long>.Success(notification.Id);

        }
    }

}

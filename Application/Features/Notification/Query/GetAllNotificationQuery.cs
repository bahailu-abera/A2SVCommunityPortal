using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notification.Dto;
using Application.Features.Notifications.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Notification.Query
{
    public class GetAllNotificationQuery : IRequest<CommonResponse<List<NotificationDto>>>
    {
        public string UserId { get; set; }
    }

    public class GetAllNotificationQueryHandler : IRequestHandler<GetAllNotificationQuery, CommonResponse<List<NotificationDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllNotificationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<List<NotificationDto>>> Handle(GetAllNotificationQuery request, CancellationToken cancellationToken)
        {
            var notifications = await _unitOfWork.NotificationRepo
                .GetAllAsync()
                .Where;

            var result = _mapper.Map<List<NotificationDto>>(notifications);
            return CommonResponse<List<NotificationDto>>.Success(result);
        }
    }
}
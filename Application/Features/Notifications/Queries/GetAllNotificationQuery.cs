using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Dtos;

using AutoMapper;

using Domain.Common;

using MediatR;

namespace Application.Features.Notifications.Queries
{
    public class GetAllNotificationQuery : IRequest<CommonResponse<PaginatedList<NotificationDto>>>
    {
        public string UserId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class GetAllNotificationQueryHandler
        : IRequestHandler<GetAllNotificationQuery, CommonResponse<PaginatedList<NotificationDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllNotificationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<PaginatedList<NotificationDto>>> Handle(
            GetAllNotificationQuery request,
            CancellationToken cancellationToken
        )
        {
            var notifications = await _unitOfWork.NotificationRepository.GetAllNotifications(
                request.UserId,
                request.PageNumber,
                request.PageSize
            );

            return CommonResponse<PaginatedList<NotificationDto>>.Success(
                new PaginatedList<NotificationDto>(
                    _mapper.Map<List<NotificationDto>>(notifications.Items),
                    notifications.TotalCount
                )
            );
        }
    }
}

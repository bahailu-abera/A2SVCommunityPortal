using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Notifications.Queries
{
    public class GetNotificationByIdQuery : IRequest<CommonResponse<NotificationDto>>
    {
        public long Id { get; set; }
    }

    public class GetNotificationByIdQueryHandler
        : IRequestHandler<GetNotificationByIdQuery, CommonResponse<NotificationDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetNotificationByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<NotificationDto>> Handle(
            GetNotificationByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var notification = await _unitOfWork.NotificationRepository.GetByIdAsync(request.Id);
            var result = _mapper.Map<NotificationDto>(notification);
            return CommonResponse<NotificationDto>.Success(result);
        }
    }
}

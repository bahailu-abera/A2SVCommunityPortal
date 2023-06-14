using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Notifications.Query
{
    public class GetAllNotificationQuery : IRequest<CommonResponse<List<NotificationDto>>>
    {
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
            var notification = await _unitOfWork.NotificationRepo.GetAllAsync();

            var result = _mapper.Map<List<NotificationDto>>(notification);
            return CommonResponse<List<NotificationDto>>.Success(result);
        }
    }
}
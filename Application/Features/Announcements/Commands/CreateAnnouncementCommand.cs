using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Dtos;
using Application.Features.Announcements.Dtos.Validators;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Announcements.Commands
{
    public class CreateAnnouncementCommand : IRequest<CommonResponse<long>>
    {
        public CreateAnnouncementDto Announcement { get; set; }
    }

    public class CreateAnnouncementCommandHandler
        : IRequestHandler<CreateAnnouncementCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateAnnouncementCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateAnnouncementCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateAnnouncementDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Announcement,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var announcement = _mapper.Map<Announcement>(request.Announcement);
            await _unitOfWork.AnnouncementRepository.AddAsync(announcement);

            var users = _unitOfWork.UserManager.Users;

            foreach (var user in users)
            {
                await NotifyAsync(announcement, user.Id);
            }

            if (await _unitOfWork.SaveAsync() > 0)
            {
                return CommonResponse<long>.Success(announcement.Id);
            }

            return CommonResponse<long>.Failure("Error while saving changes");
        }

        public async Task NotifyAsync(Announcement announcement, string userId)
        {
            var notification = new AnnouncementNotification(announcement)
            {
                UserId = userId
            };

            await _unitOfWork.NotificationRepository.AddAsync(notification);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Dto;

using AutoMapper;

using Domain;
using Domain.Common;

using MediatR;

namespace Application.Features.Profile.Command
{
    public class ApplyCommand : IRequest<CommonResponse<WaitlistDto>>
    {
        public string UserId { get; set; }
    }

    public class ApplyCommandHandler : IRequestHandler<ApplyCommand, CommonResponse<WaitlistDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApplyCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<WaitlistDto>> Handle(
            ApplyCommand request,
            CancellationToken cancellationToken
        )
        {
            bool isuserProfileComplete =
                await _unitOfWork.UserProfileRepository.DoesUserMeetCriteria(request.UserId);

            if (!isuserProfileComplete)
            {
                return CommonResponse<WaitlistDto>.Failure("Your Profile is not complete");
            }

            string userId = request.UserId;
            var standings = await _unitOfWork.StandingsRepository.GetStandingsByUserId(userId);

            // check is user is applied before or has a waitlist
            var waitlistexist = await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(
                userId
            );

            if (waitlistexist != null)
            {
                return CommonResponse<WaitlistDto>.Failure("You have been applied before :)");
            }

            // Check if the user has attended two contests
            if (standings.Count >= 2)
            {
                /** User has attended two contests, update waitlist
                    status to "accepted"
                **/
                var user = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(userId);

                var createWaitlistDto = new CreateWaitlistDto
                {
                    Status = WaitlistStatus.Pending,
                    AppUserId = userId
                };

                var waitlist = _mapper.Map<Waitlist>(createWaitlistDto);
                waitlist.AppUser = user.AppUser;
                await _unitOfWork.WaitlistRepository.AddAsync(waitlist);

                if (await _unitOfWork.SaveAsync() == 0)
                {
                    return CommonResponse<WaitlistDto>.Failure("Error while saving Waitlist");
                }

                var notification = new Notification
                {
                    Title = "Application Acceptance",
                    Content =
                        "You have been added to waitlist  and you will be joining a group soon.",
                    UserId = userId,
                    Type = NotificationType.APPLICATION_STATUS
                };

                await _unitOfWork.NotificationRepository.AddAsync(notification);

                var waitlistDto = _mapper.Map<WaitlistDto>(waitlist);

                return CommonResponse<WaitlistDto>.Success(waitlistDto);
            }
            else
            {
                // User has not attended two contests, return an error response
                return CommonResponse<WaitlistDto>.Failure(
                    "You need to attend at least two contests"
                );
            }
        }
    }
}

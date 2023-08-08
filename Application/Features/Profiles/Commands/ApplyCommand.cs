using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Profiles.Dto;
using Application.Features.Profiles.Dtos.Validations;
using Application.Features.Waitlists.Dtos;

using AutoMapper;
using Domain.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Profiles.Commands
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
            var applicationDto = new ApplyDto { UserId = request.UserId };

            var validator = new ApplicationValidation(_unitOfWork);
            var validationResult = await validator.ValidateAsync(applicationDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommonResponse<WaitlistDto>.Failure("Validation Error");
            }

            var user = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(request.UserId);

            var waitlistDto = new CreateWaitlistDto
            {
                Status = WaitlistStatus.Pending,
                AppUserId = request.UserId
            };

            var waitlist = _mapper.Map<Waitlist>(waitlistDto);
            waitlist.AppUser = user.AppUser;

            var notification = new ApplicationAcceptanceNotification
            {
                UserId = request.UserId,
            };

            await _unitOfWork.WaitlistRepository.AddAsync(waitlist);

            await _unitOfWork.NotificationRepository.AddAsync(notification);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<WaitlistDto>.Failure("Error while saving change");
            }

            return CommonResponse<WaitlistDto>.Success(_mapper.Map<WaitlistDto>(waitlist));
        }
    }
}

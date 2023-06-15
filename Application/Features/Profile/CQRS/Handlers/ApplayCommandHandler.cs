using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Profile.CQRS.Commands;
using Application.Features.Waitlist.Dto;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Profile.CQRS.Handlers
{
    public class ApplayCommandHandler : IRequestHandler<ApplayCommand, CommonResponse<WaitlistDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApplayCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<WaitlistDto>> Handle(ApplayCommand request, CancellationToken cancellationToken)
        {
            var isuserProfileComplete = await _unitOfWork.UserProfileRepository.DoesUserMeetCriteria(request.UserId);
            if (!isuserProfileComplete)
            {
                return CommonResponse<WaitlistDto>.Failure("Your Profile is not complete");
            }
            var userId = request.UserId;
            var standings = await _unitOfWork.StandingsRepo.GetStandingsByUserId(userId);

            // Check if the user has attended two contests
            if (standings.Count >= 2)
            {
                // User has attended two contests, update waitlist status to "accepted"
                var user = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(userId);


                // var waitlistDto = _mapper.Map<WaitlistDto>(user.WaitlistStatus);
                return CommonResponse<WaitlistDto>.Failure("waitlistDto");
            }
            else
            {
                // User has not attended two contests, return an error response
                return CommonResponse<WaitlistDto>.Failure("You need to attend at least two contests");
            }

        }
    }
}
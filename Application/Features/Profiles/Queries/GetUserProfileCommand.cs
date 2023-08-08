using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Profiles.Dtos;

using AutoMapper;
using Domain.Entities;
using MediatR;

using Microsoft.AspNetCore.Identity;

namespace Application.Features.Profiles.Queries
{
    public class GetUserProfileCommand : IRequest<CommonResponse<UserProfileDto>>
    {
        public string UserId { get; set; }
    }

    public class GetUserProfileStudentCommandHandler
        : IRequestHandler<GetUserProfileCommand, CommonResponse<UserProfileDto>>
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IUserProfileRepository _userProfileRepository;
        private readonly IMapper _mapper;

        public GetUserProfileStudentCommandHandler(
            UserManager<AppUser> userManager,
            IUserProfileRepository userProfileRepository,
            IMapper mapper
        )
        {
            _userManager = userManager;
            _userProfileRepository = userProfileRepository;
            _mapper = mapper;
        }

        public async Task<CommonResponse<UserProfileDto>> Handle(
            GetUserProfileCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = await _userManager.FindByIdAsync(request.UserId);

            if (user == null)
            {
                return null;
            }

            var profile = await _userProfileRepository.GetByUserIdAsync(request.UserId);

            var profileDto = _mapper.Map<UserProfileDto>(profile);
            profileDto.Email = user.Email;

            return CommonResponse<UserProfileDto>.Success(profileDto);
        }
    }
}

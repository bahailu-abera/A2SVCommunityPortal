using Application.Common;
using Application.Common.Exceptions;
using Application.Contracts.Persistence;
using Application.Features.Profile.CQRS.Query;
using Application.Features.Profile.DTOs;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Profile.CQRS.Handlers;

public class
    GetUserProfileStudentCommandHandler : IRequestHandler<GetUserProfileCommand, CommonResponse<UserProfileDto>>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IMapper _mapper;

    public GetUserProfileStudentCommandHandler(UserManager<AppUser> userManager,
        IUserProfileRepository userProfileRepository, IMapper mapper)
    {
        _userManager = userManager;
        _userProfileRepository = userProfileRepository;
        _mapper = mapper;
    }

    public async Task<CommonResponse<UserProfileDto>> Handle(GetUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) throw new NotFoundException(nameof(AppUser), request.UserId);

        var profile = await _userProfileRepository.GetByUserIdAsync(request.UserId);
        var profileDto = _mapper.Map<UserProfileDto>(profile);
        profileDto.Email = user.Email;

      /*  /if (profileDto.ProfilePicture != null)
        {
            profileDto.ProfilePictureUrl = profileDto.ProfilePicture.Url;
        }

        if (profileDto.Cv != null)
        {
            profileDto.CvUrl = profileDto.Cv.Url;
        }*/

        return CommonResponse<UserProfileDto>.Success(profileDto);
    }
}
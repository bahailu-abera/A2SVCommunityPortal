using Application.Common;
using Application.Common.Exceptions;
using Application.Contracts.Persistence;
using Application.Features.Profile.CQRS.Commands;
using Application.Features.Profile.DTOs;
using Application.Features.Profile.DTOs.Validation;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Profile.CQRS.Handlers;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, CommonResponse<UserProfileDto>>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateUserProfileCommandHandler(UserManager<AppUser> userManager,
        IUnitOfWork unitOfWork, IMapper mapper)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CommonResponse<UserProfileDto>> Handle(UpdateUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new UpdateUserProfileDtoValidation();
        var validationResult = await validator.ValidateAsync(request.UpdateUserProfileDto, cancellationToken);

        if (validationResult.IsValid == false)
            throw new ValidationException(validationResult.Errors);

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null) throw new NotFoundException(nameof(AppUser), request.UserId);

        var profile = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(request.UserId);
        user.Email = request.UpdateUserProfileDto.Email;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded) throw new Exception("Failed to update email");

        _mapper.Map(request.UpdateUserProfileDto, profile);
        _unitOfWork.UserProfileRepository.UpdateAsync(profile);

        if (await _unitOfWork.SaveAsync() <= 0)
            return CommonResponse<UserProfileDto>.Failure("Failed to update profile");

        var profileDto = _mapper.Map<UserProfileDto>(user.UserProfile);
        profileDto.Email = user.Email;
        return CommonResponse<UserProfileDto>.Success(profileDto);
    }
}
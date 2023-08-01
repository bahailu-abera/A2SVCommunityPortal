using Application.Common;
using Application.Common.Exceptions;
using Application.Contracts.Infrastructure;
using Application.Contracts.Persistence;
using Application.Features.Profile.Dto;
using Application.Features.Profile.Dto.Validation;

using AutoMapper;

using Domain;

using MediatR;

using Microsoft.AspNetCore.Identity;

namespace Application.Features.Profile.Command
{
    public class UpdateUserProfileCommand : IRequest<CommonResponse<UserProfileDto>>
    {
        public string UserId { get; set; }
        public UpdateUserProfileDto UpdateUserProfileDto { get; set; }
    }

    public class UpdateUserProfileCommandHandler
        : IRequestHandler<UpdateUserProfileCommand, CommonResponse<UserProfileDto>>
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileUploader _fileUploader;

        public UpdateUserProfileCommandHandler(
            UserManager<AppUser> userManager,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IFileUploader fileUploader
        )
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileUploader = fileUploader;
        }

        public async Task<CommonResponse<UserProfileDto>> Handle(
            UpdateUserProfileCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateUserProfileDtoValidation();
            var validationResult = await validator.ValidateAsync(
                request.UpdateUserProfileDto,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<UserProfileDto>.FailureWithError(
                    "ValidationError",
                    validationResult.Errors
                );
            }

            var user =
                await _userManager.FindByIdAsync(request.UserId)
                ?? throw new NotFoundException(nameof(AppUser), request.UserId);

            var oldUser = await _unitOfWork.UserManager.FindByEmailAsync(
                request.UpdateUserProfileDto.Email
            );

            if (oldUser != null && oldUser.Id != request.UserId)
            {
                return CommonResponse<UserProfileDto>.Failure("Email already exists");
            }

            var profile = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(request.UserId);

            user.Email = request.UpdateUserProfileDto.Email;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new IdentityException("Failed to update email", result.Errors.ToList());
            }

            _mapper.Map(request.UpdateUserProfileDto, profile);

            if (request.UpdateUserProfileDto.Cv != null)
            {
                var cvResult = await _fileUploader.UploadAsync(request.UpdateUserProfileDto.Cv);

                if (profile.ProfilePicture != null)
                {
                    await _fileUploader.DeleteAsync(profile.ProfilePicture.PublicId);
                }

                var uploadedFile = new UploadedFile
                {
                    Url = cvResult.Url,
                    Type = cvResult.Type,
                    PublicId = cvResult.PublicId
                };

                uploadedFile = await _unitOfWork.FileRepository.AddAsync(uploadedFile);

                profile.Cv = uploadedFile;
                profile.CvUploadedFileId = uploadedFile.Id;
            }

            if (request.UpdateUserProfileDto.ProfilePicture != null)
            {
                var prResult = await _fileUploader.UploadAsync(
                    request.UpdateUserProfileDto.ProfilePicture
                );

                if (profile.Cv != null)
                {
                    await _fileUploader.DeleteAsync(profile.Cv.PublicId);
                }

                var uploadedFile = new UploadedFile
                {
                    Url = prResult.Url,
                    Type = prResult.Type,
                    PublicId = prResult.PublicId
                };

                uploadedFile = await _unitOfWork.FileRepository.AddAsync(uploadedFile);
                profile.AvatarUploadedFileId = uploadedFile.Id;
                profile.ProfilePicture = uploadedFile;
            }

            _unitOfWork.UserProfileRepository.UpdateAsync(profile);

            if (await _unitOfWork.SaveAsync() <= 0)
            {
                return CommonResponse<UserProfileDto>.Failure("Failed to update profile");
            }

            var profileDto = _mapper.Map<UserProfileDto>(user.UserProfile);
            profileDto.Email = user.Email!;

            return CommonResponse<UserProfileDto>.Success(profileDto);
        }
    }
}

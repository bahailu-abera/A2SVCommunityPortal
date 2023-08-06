using Application.Common;
using Application.Common.Exceptions;
using Application.Contracts.Infrastructure;
using Application.Contracts.Persistence;
using Application.Features.Profiles.Dto;
using Application.Features.Profiles.Dto.Validations;

using AutoMapper;

using Domain;

using MediatR;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;


namespace Application.Features.Profiles.Command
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

            var existingUserByEmail = await _unitOfWork.UserManager.FindByEmailAsync(
                request.UpdateUserProfileDto.Email
            );

            if (existingUserByEmail != null && existingUserByEmail.Id != request.UserId)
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

            var cv = request.UpdateUserProfileDto.Cv;
            var picture = request.UpdateUserProfileDto.ProfilePicture;

            _mapper.Map(request.UpdateUserProfileDto, profile);

            if (cv != null)
            {
                var uploadedFile = await UploadAsync(cv);

                if (profile.Cv != null)
                {
                    await DeleteExistingFile(profile.Cv.PublicId);
                }

                profile.Cv = uploadedFile;
                profile.CvUploadedFileId = uploadedFile.Id;
            }

            if (picture != null)
            {
                var uploadedFile = await UploadAsync(picture);

                if (profile.ProfilePicture != null)
                {
                    await DeleteExistingFile(profile.ProfilePicture.PublicId);
                }

                profile.AvatarUploadedFileId = uploadedFile.Id;
                profile.ProfilePicture = uploadedFile;
            }

            _unitOfWork.UserProfileRepository.UpdateAsync(profile);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<UserProfileDto>.Failure("Failed to update profile");
            }

            var profileDto = _mapper.Map<UserProfileDto>(user.UserProfile);
            profileDto.Email = user.Email!;

            return CommonResponse<UserProfileDto>.Success(profileDto);
        }

        public async Task<UploadedFile> UploadAsync(IFormFile file)
        {
                var result = await _fileUploader.UploadAsync(file);

                var uploadedFile = new UploadedFile
                {
                    Url = result.Url,
                    Type = result.Type,
                    PublicId = result.PublicId
                };

                await _unitOfWork.FileRepository.AddAsync(uploadedFile);

                return uploadedFile;
        }

        public async Task DeleteExistingFile(string publicId)
        {
            await _fileUploader.DeleteAsync(publicId);
        }
    }
}

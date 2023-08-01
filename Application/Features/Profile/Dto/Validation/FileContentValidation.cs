#nullable enable
using Application.Common;
using FileTypeChecker;

using FluentValidation;

using Microsoft.AspNetCore.Http;

namespace Application.Features.Profile.Dto.Validation
{
    public class FileContentValidation : AbstractValidator<UpdateUserProfileDto>
    {
        public FileContentValidation()
        {
            RuleFor(p => p.ProfilePicture)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("File is required.")
                .NotEmpty()
                .WithMessage("File is empty.")
                .MustAsync(IsValidAsync)
                .WithMessage("File type is not supported.")
                .Must((p) => p?.Length <= (long)ConstValue.FileUploadMaxSize)
                .WithMessage(
                    $"File size must be less than or equal to {ConstValue.FileUploadMaxSize} bytes."
                );
        }

        public static async Task<bool> IsValidAsync(
            IFormFile? file,
            CancellationToken cancellationToken
        )
        {
            if (file is null)
            {
                return false;
            }

            using var stream = file.OpenReadStream();

            return await Task.FromResult(FileTypeValidator.IsTypeRecognizable(stream));
        }
    }
}

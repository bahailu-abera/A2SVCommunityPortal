#nullable enable
using Application.Common;
using FileTypeChecker;

using FluentValidation;

using Microsoft.AspNetCore.Http;

namespace Application.Features.Profiles.Dtos.Validations
{
    public class FileContentValidation : AbstractValidator<UpdateUserProfileDto>
    {
        public FileContentValidation()
        {
            RuleFor(p => p.ProfilePicture)
                .Cascade(CascadeMode.Stop)
                .MustAsync(IsValidAsync)
                .WithMessage("File type is not supported.")
                .Must((p) => p?.Length <= (long)ConstValue.FileUploadMaxSize)
                .WithMessage(
                    $"File size must be less than or equal to {ConstValue.FileUploadMaxSize} bytes."
                )
                .When(p => p.ProfilePicture != null);

            RuleFor(p => p.Cv)
                .Cascade(CascadeMode.Stop)
                .MustAsync(IsValidAsync)
                .WithMessage("File type is not supported.")
                .Must((p) => p?.Length <= (long)ConstValue.FileUploadMaxSize)
                .WithMessage(
                    $"File size must be less than or equal to {ConstValue.FileUploadMaxSize} bytes."
                )
                .When(p => p.Cv != null);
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

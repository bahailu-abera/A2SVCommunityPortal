using Application.Common;
using Application.Common.Exceptions;
using Application.Contracts.Infrastructure;

using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

using Microsoft.AspNetCore.Http;

namespace Infrastructure
{
    public class FileUploader : IFileUploader
    {
        private readonly Cloudinary _cloudinary;

        public FileUploader(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }

        public async Task<UploadedFileDto> UploadAsync(IFormFile file)
        {
            var fileParam = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, file.OpenReadStream()),
            };

            var uploadResult = await _cloudinary.UploadAsync(fileParam);

            if (uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new CloudinaryUploadException("Failed to upload file to Cloudinary");
            }

            var uploadedFile = new UploadedFileDto()
            {
                Url = uploadResult.SecureUrl.ToString(),
                Type = file.ContentType.Split("/")[0],
                PublicId = uploadResult.PublicId,
            };

            return uploadedFile;
        }

        public async Task<bool> DeleteAsync(string publicId)
        {
            var destroyResult = await _cloudinary.DestroyAsync(new DeletionParams(publicId));

            return destroyResult.StatusCode != System.Net.HttpStatusCode.OK;
        }
    }
}

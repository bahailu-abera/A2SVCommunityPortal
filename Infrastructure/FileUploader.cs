using Application.Common;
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

        public async Task<UploadedFileInfo> Upload(IFormFile file)
        {
            var fileParam = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, file.OpenReadStream()),
            };

            var uploadResult = await _cloudinary.UploadAsync(fileParam);

            if (uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
            {
                return new();
            }

            var uploadedFile = new UploadedFileInfo()
            {
                Url = uploadResult.SecureUrl.ToString(),
                Type = file.ContentType.Split("/")[0],
                PublicId = uploadResult.PublicId
            };

            return uploadedFile;
        }

        public async Task<bool> Delete(string publicId)
        {
            var destroyResult = await _cloudinary.DestroyAsync(new DeletionParams(publicId));

            return destroyResult.StatusCode != System.Net.HttpStatusCode.OK;
        }
    }
}

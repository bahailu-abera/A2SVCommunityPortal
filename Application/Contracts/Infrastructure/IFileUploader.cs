using Application.Common;

using Microsoft.AspNetCore.Http;

namespace Application.Contracts.Infrastructure
{
    public interface IFileUploader
    {
        public Task<UploadedFileDto> UploadAsync(IFormFile file);
        public Task<bool> DeleteAsync(string publicId);
    }
}

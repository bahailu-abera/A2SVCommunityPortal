using Application.Common;
using Microsoft.AspNetCore.Http;

namespace Application.Contracts.Infrastructure;

public interface IFileUploader 
{
    public Task<UploadedFileInfo> Upload(IFormFile file);
    public Task<bool> Delete(string publicId);
}
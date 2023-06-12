using Microsoft.AspNetCore.Http;

namespace Application.Contracts.Infrastructure;

public interface IFileUploader
{
    public Task<object> Upload(IFormFile file);
    public Task<bool> Delete(string publicId);
}
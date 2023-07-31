using Domain;

using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity
{
    public interface IJwtFactory
    {
        Task<SecurityToken> GenerateTokenAsync(AppUser user);
    }
}

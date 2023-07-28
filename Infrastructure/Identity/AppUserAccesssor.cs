using System.Security.Claims;

using Application.Contracts.Identity;

using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Infrastructure.Identity
{
    public class AppUserAccesssor : IAppUserAccessor
    {
        public readonly IHttpContextAccessor _httpContextAccessor;

        public AppUserAccesssor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetEmail()
        {
            return _httpContextAccessor.HttpContext.User.FindFirstValue(
                JwtRegisteredClaimNames.UniqueName
            );
        }
    }
}

#nullable enable
using Application.Features.Auth.Dto;

using Domain;
using Domain.Common;

namespace Application.Contracts.Persistence
{
    public interface IWaitlistRepository : IGenericRepository<Waitlist>
    {
        Task<Waitlist?> GetWaitlistByUserIdAsync(string UserId);
        Task<PaginatedList<UserInWaitlistDto>> GetAllPendingUsers(
            int pageNumber,
            int pageSize,
            string searchTerm
        );
    }
}

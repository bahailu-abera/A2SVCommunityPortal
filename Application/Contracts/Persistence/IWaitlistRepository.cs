#nullable enable
using Application.Features.Auth.Dto;
using Domain.Common;
using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IWaitlistRepository : IGenericRepository<Waitlist>
    {
        Task<long> GetNumberOfPendingWaitlist();
        Task<Waitlist?> GetWaitlistByUserIdAsync(string UserId);
        Task<PaginatedList<UserInWaitlistDto>> GetAllPendingUsers(
            int pageNumber,
            int pageSize,
            string searchTerm
        );
    }
}

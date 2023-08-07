using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IUserProfileRepository : IGenericRepository<UserProfile>
    {
        Task<UserProfile> GetByIdAsync(string userId);
        Task<bool> Exists(string userId);
        Task<UserProfile> GetByUserIdAsync(string userId);
        Task<bool> DoesUserProfileCompleteAsync(string userId);
        Task<AppUser> GetUserByCodeforcesHandleAsync(string handle);
        Task<bool> CheckExistingCodeforceAccountAsync(string userCodeforceUrl);
    }
}

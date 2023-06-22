using Domain;

namespace Application.Contracts.Persistence;

public interface IUserProfileRepository : IGenericRepository<UserProfile>
{
    Task<UserProfile> GetByUserIdAsync(string userId);
    Task<bool> DoesUserMeetCriteria(string userId);
    Task<bool> CheckExistingCodeforceAccount(string userCodeforceUrl);

}
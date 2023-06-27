using Application.Contracts.Persistence;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class UserProfileRepository : GenericRepository<UserProfile>, IUserProfileRepository
{
    private readonly AppDbContext _dbContext;

    public UserProfileRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserProfile> GetByUserIdAsync(string userId)
    {
        return _dbContext.UserProfiles
            .AsNoTracking()
            .Include(p => p.Cv)
            .Include(p => p.ProfilePicture)
            .FirstOrDefaultAsync(u => u.AppUserId == userId);
    }
    public async Task<bool> DoesUserMeetCriteria(string userId)
    {
        // Retrieve the user by ID from your data source (e.g., database)
        UserProfile profile = await GetByUserIdAsync(userId);

        // Check if the user exists and has a filled profile
        if (profile != null)
        {

            // Check if all required fields are filled
            if (!string.IsNullOrEmpty(profile.FullName) &&

                !string.IsNullOrEmpty(profile.TelegramUsername) &&
                !string.IsNullOrEmpty(profile.Country) &&
                !string.IsNullOrEmpty(profile.PhoneNumber) &&
                !string.IsNullOrEmpty(profile.University) &&
                !string.IsNullOrEmpty(profile.Department) &&
                profile.GraduationYear.HasValue &&
                !string.IsNullOrEmpty(profile.FavoriteLanguage) &&
                profile.CvUploadedFileId != 0 && profile.Cv != null &&
                !string.IsNullOrEmpty(profile.ShortBio) &&
                !string.IsNullOrEmpty(profile.LeetCodeHandle) &&
                !string.IsNullOrEmpty(profile.HackerrankHandle) &&
                !string.IsNullOrEmpty(profile.CodeforcesHandle) &&
                (!string.IsNullOrEmpty(profile.GitHubHandle) || !string.IsNullOrEmpty(profile.LinkedInHandle)))
            {

                return true;

            }
        }

        return false;
    }
    
    public async Task<AppUser> GetUserByCodeforcesHandle(string handle)
    {
        var profile = await _dbContext.UserProfiles
            .Include(p => p.AppUser)
            .FirstOrDefaultAsync(p => handle.ToLower() == p.CodeforcesHandle.ToLower());
        return profile?.AppUser;
    }

    public async Task<bool> CheckExistingCodeforceAccount(string userCodeforceUrl)
    {
        var result = await _dbContext.UserProfiles
           .AsNoTracking()
           .FirstOrDefaultAsync(u => u.CodeforcesHandle == userCodeforceUrl);

        return result != null;
    }
}
using Application.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class UserProfileRepository : GenericRepository<UserProfile>, IUserProfileRepository
    {
        private readonly AppDbContext _dbContext;

        public UserProfileRepository(AppDbContext dbContext)
            : base(dbContext)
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

        public async Task<bool> DoesUserProfileCompleteAsync(string userId)
        {
            var profile = await GetByUserIdAsync(userId);

            if (
                profile != null
                && !string.IsNullOrEmpty(profile.FullName)
                && !string.IsNullOrEmpty(profile.TelegramUsername)
                && !string.IsNullOrEmpty(profile.Country)
                && !string.IsNullOrEmpty(profile.PhoneNumber)
                && !string.IsNullOrEmpty(profile.University)
                && !string.IsNullOrEmpty(profile.Department)
                && profile.GraduationYear.HasValue
                && !string.IsNullOrEmpty(profile.FavoriteLanguage)
                && profile.CvUploadedFileId != 0
                && profile.Cv != null
                && !string.IsNullOrEmpty(profile.ShortBio)
                && !string.IsNullOrEmpty(profile.LeetCodeHandle)
                && !string.IsNullOrEmpty(profile.HackerrankHandle)
                && !string.IsNullOrEmpty(profile.CodeforcesHandle)
                && (
                    !string.IsNullOrEmpty(profile.GitHubHandle)
                    || !string.IsNullOrEmpty(profile.LinkedInHandle)
                )
            )
            {
                return true;
            }

            return false;
        }

        public async Task<AppUser> GetUserByCodeforcesHandleAsync(string handle)
        {
            var profile = await _dbContext.UserProfiles
                .Include(p => p.AppUser)
                .FirstOrDefaultAsync(p => handle.ToLower() == p.CodeforcesHandle.ToLower());

            return profile?.AppUser;
        }

        public async Task<bool> CheckExistingCodeforceAccountAsync(string userCodeforceUrl)
        {
            var result = await _dbContext.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.CodeforcesHandle == userCodeforceUrl);

            return result != null;
        }

        public async Task<UserProfile> GetByIdAsync(string userId)
        {
            return await GetByUserIdAsync(userId);
        }

        public async Task<bool> Exists(string userId)
        {
            var entity = await _dbContext.Set<AppUser>().FindAsync(userId);

            return entity != null;
        }
    }
}

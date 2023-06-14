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
        return _dbContext.UserProfiles.FirstOrDefaultAsync(u => u.AppUserId == userId);
    }
}
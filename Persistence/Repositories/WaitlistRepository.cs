using Application.Contracts.Persistence;
using Application.Features.Auth.Dtos;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class WaitlistRepository : GenericRepository<Waitlist>, IWaitlistRepository
    {
        private readonly AppDbContext _dbContext;

        public WaitlistRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Waitlist?> GetWaitlistByUserIdAsync(string userId)
        {
            return await _dbContext.Waitlists.FirstOrDefaultAsync(w => w.AppUserId == userId);
        }

        public async Task<PaginatedList<UserInWaitlistDto>> GetAllPendingUsers(
            int pageNumber,
            int pageSize,
            string searchTerm
        )
        {
            var allWaitListInPendingState = _dbContext.Waitlists
                .Include(w => w.AppUser)
                .ThenInclude(a => a.UserProfile)
                .Where(w => w.Status == WaitlistStatus.Pending)
                .AsEnumerable();

            if (searchTerm.Any())
            {
                allWaitListInPendingState = allWaitListInPendingState.Where(
                    w =>
                        w.AppUser.UserProfile.FullName.Contains(
                            searchTerm,
                            StringComparison.OrdinalIgnoreCase
                        )
                );
            }

            int count = allWaitListInPendingState.Count();

            var usersInRequiredPage = allWaitListInPendingState
                .OrderBy(w => w.DateCreated)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(
                    w =>
                        new UserInWaitlistDto
                        {
                            UserId = w.AppUserId,
                            FullName = w.AppUser.UserProfile.FullName,
                            ProfilePhotoUrl = w.AppUser.UserProfile.ProfilePicture?.Url,
                            WaitlistCreationDate = w.DateCreated,
                        }
                )
                .ToList();

            return new PaginatedList<UserInWaitlistDto>(usersInRequiredPage, count);
        }

        public async Task<long> GetNumberOfPendingWaitlist()
        {
            var result = await _dbContext.Waitlists
                                        .Where(waitlist => waitlist.Status == WaitlistStatus.Pending)
                                        .ToListAsync();
            return result.Count;
        }
    }
}

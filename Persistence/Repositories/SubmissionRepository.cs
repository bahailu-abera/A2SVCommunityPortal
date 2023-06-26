using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Dto;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class SubmissionRepository : GenericRepository<Submission>, ISubmissionRepository
    {
        private readonly AppDbContext _dbContext;

        public SubmissionRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<List<Submission>> GetAllPopulatedAsync()
        {
            return await _dbContext.Submissions
                .Include(p => p.Contest)
                .Include(p => p.Question)
                .Include(p => p.AppUser)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<Submission>> GetByContestId(long contestId)
        {
            return _dbContext.Submissions
                .Include(p => p.Question)
                .Include(p => p.AppUser)
                .AsNoTracking()
                .Where(p => p.ContestId == contestId)
                .ToListAsync();
        }

        public async Task<Submission> GetByIdPopulatedAsync(long id)
        {
            return await _dbContext.Submissions
                .Include(p => p.Contest)
                .Include(p => p.Question)
                .Include(p => p.AppUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
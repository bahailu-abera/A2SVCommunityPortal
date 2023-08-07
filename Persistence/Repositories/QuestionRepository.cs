using Application.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
    {
        private readonly AppDbContext _dbContext;

        public QuestionRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Question> GetByIdPopulatedAsync(long id)
        {
            return await _dbContext.Questions
                .Include(p => p.Contest)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Question>> GetAllPopulatedAsync()
        {
            return await _dbContext.Questions.Include(p => p.Contest).AsNoTracking().ToListAsync();
        }

        public async Task<Question> GetQuestionByNameAndContestId(long contestId, string name)
        {
            return await _dbContext.Questions.FirstOrDefaultAsync(
                q => q.Name.ToLower() == name.ToLower() && q.ContestId == contestId
            );
        }
    }
}

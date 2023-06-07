using Application.Contracts.Persistence;


namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private IContestRepository _contestRepositry;

        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IContestRepository ContestsRepo
        {
            get
            {
                if (_contestRepositry == null)
                    _contestRepositry = new ContestRepository(_dbContext);
                return _contestRepositry;
            }
        }

        public void Dispose()
        {
            _dbContext.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<int> SaveAsync()
        {  
            return await _dbContext.SaveChangesAsync();
        }
    }
}

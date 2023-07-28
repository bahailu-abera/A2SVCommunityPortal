namespace Application.Contracts.Persistence
{
    public interface IGenericRepository<T>
    {
        Task<T> GetByIdAsync(long Id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<bool> Exists(long Id);
        void UpdateAsync(T entity);
        void DeleteAsync(T entity);
    }
}

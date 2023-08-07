using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IStepRepository : IGenericRepository<Step>
    {
        Task<Step> GetByIdWithSubStepsAsync(long id);
        Task<List<Step>> GetAllStepsWithSubStepsAsync();
        Task<bool> IsOrderUnique(int Order);
    }
}

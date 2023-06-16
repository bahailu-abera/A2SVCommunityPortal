using Domain;

namespace Application.Contracts.Persistence
{
    public interface IWaitlistRepository : IGenericRepository<Waitlist>
    {
        Task<Waitlist> GetWaitlistByUserIdAsync(string UserId);

    }
}
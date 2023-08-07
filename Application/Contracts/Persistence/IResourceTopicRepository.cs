using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface IResourceTopicRepository : IGenericRepository<ResourceTopic>
    {
        Task<List<ResourceTopic>> GetResourceTopics();
    }
}

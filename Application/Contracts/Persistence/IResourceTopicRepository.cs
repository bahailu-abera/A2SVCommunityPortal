using Application.Features.Resource.DTOs;
using Domain;

namespace Application.Contracts.Persistence
{
    public interface IResourceTopicRepository : IGenericRepository<ResourceTopic>
    {
        Task<List<ResourceTopic>> GetResourceTopics();
    }
}
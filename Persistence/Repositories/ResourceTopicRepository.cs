using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Persistence;
using Application.Features.Resource.DTOs;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class ResourceTopicRepository : GenericRepository<ResourceTopic>, IResourceTopicRepository
    {
        private readonly AppDbContext _context;
        
        public ResourceTopicRepository(AppDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }
            
        public async Task<List<ResourceTopic>> GetResourceTopics()
        {
            return await _context.ResourceTopics.Include(r => r.Resources).ToListAsync();   
        }
    }
}

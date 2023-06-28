using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Persistence;
using Application.Features.Resource.DTOs;
using Domain;

namespace Persistence.Repositories
{
    public class ResourceRepository : GenericRepository<Resource>, IResourceRepository
    {
        private readonly AppDbContext _context;
        public ResourceRepository(AppDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

    }
}

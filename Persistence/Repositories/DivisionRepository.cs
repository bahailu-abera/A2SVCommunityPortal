using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Persistence;
using Domain;

namespace Persistence.Repositories
{
    public class DivisionRepository : GenericRepository<Division>, IDivisionRepository
    {
        private readonly AppDbContext _context;
        public DivisionRepository(AppDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }
    }
}

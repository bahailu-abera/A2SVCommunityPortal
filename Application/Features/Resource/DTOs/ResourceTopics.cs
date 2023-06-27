using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Resource.DTOs
{
    public class ResourceTopicsDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public IEnumerable<ResourceListDto> Resources { get; set; }
    }
}

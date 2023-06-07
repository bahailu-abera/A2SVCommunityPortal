using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Common;

namespace Application.Features.ApplicationEntity.Dto
{
    public interface IApplicationDto
    {
        public string Status { get; set; }
    }
}
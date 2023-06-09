using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Common;
using Domain.Common;

namespace Application.Features.ApplicationEntity.Dto
{
    public class UpdateApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }

    }
}
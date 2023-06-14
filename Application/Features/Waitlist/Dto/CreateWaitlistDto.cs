using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Waitlist.Dto
{
    public class CreateWaitlistDto : IWaitlistDto
    {
        public string Status { get; set; }

    }
}
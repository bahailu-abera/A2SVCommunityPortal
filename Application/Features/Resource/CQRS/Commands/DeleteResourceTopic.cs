using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class DeleteResourceTopic : IRequest<CommonResponse<long>>
    {
        public long Id { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Application.Features.Resource.DTOs;
using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class UpdateResourceTopic : IRequest<CommonResponse<Unit>>
    {
        public UpdateResourceTopicDto UpdateResourceTopicDto { get; set; }
    }
}

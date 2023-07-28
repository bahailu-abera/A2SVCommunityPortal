using Application.Common;
using Application.Features.Resource.Dto;

using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class UpdateResourceTopic : IRequest<CommonResponse<Unit>>
    {
        public UpdateResourceTopicDto UpdateResourceTopicDto { get; set; }
    }
}

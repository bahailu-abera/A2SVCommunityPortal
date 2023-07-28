using Application.Common;
using Application.Features.Resource.Dto;

using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class CreateResourceTopic : IRequest<CommonResponse<long>>
    {
        public CreateTopicDto ResourceTopic { get; set; }
    }
}

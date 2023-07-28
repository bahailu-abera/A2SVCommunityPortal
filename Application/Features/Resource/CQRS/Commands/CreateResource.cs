using Application.Common;
using Application.Features.Resource.Dto;

using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class CreateResource : IRequest<CommonResponse<long>>
    {
        public CreateResourceDto Resource { get; set; }
    }
}

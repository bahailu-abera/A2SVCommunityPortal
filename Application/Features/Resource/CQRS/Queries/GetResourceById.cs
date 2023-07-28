using Application.Common;
using Application.Features.Resource.Dto;

using MediatR;

namespace Application.Features.Resource.CQRS.Queries
{
    public class GetResourceById : IRequest<CommonResponse<ResourceDto>>
    {
        public long Id { get; set; }
    }
}

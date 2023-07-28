using Application.Common;
using Application.Features.Resource.Dto;

using MediatR;

namespace Application.Features.Resource.CQRS.Queries
{
    public class GetResources : IRequest<CommonResponse<List<ResourceTopicsDto>>> { }
}

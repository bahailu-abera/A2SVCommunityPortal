using Application.Common;
using Application.Features.Resource.Dto;

using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class UpdateResource : IRequest<CommonResponse<Unit>>
    {
        public UpdateResourceDto UpdateResourceDto { get; set; }
    }
}

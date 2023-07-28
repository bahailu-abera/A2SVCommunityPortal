using Application.Common;

using MediatR;

namespace Application.Features.Resource.CQRS.Commands
{
    public class DeleteResource : IRequest<CommonResponse<long>>
    {
        public long Id { get; set; }
    }
}

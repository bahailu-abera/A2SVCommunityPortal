using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Groups.Queries
{
    public class GetTotalGroupsQuery : IRequest<CommonResponse<int>> { }

    public class GetTotalGroupsQueryHandler
        : IRequestHandler<GetTotalGroupsQuery, CommonResponse<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTotalGroupsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<int>> Handle(
            GetTotalGroupsQuery request,
            CancellationToken cancellationToken
        )
        {
            var groups = await _unitOfWork.GroupRepository.GetAllAsync();

            int totalGroups = groups.Count();

            return CommonResponse<int>.Success(totalGroups);
        }
    }
}

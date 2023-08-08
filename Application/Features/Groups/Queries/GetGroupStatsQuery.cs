using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dtos;

using MediatR;

namespace Application.Features.Groups.Queries
{
    public class GetGroupStatsQuery : IRequest<CommonResponse<GroupStatDto>> { }

    public class GetGroupStatsQueryHandler
        : IRequestHandler<GetGroupStatsQuery, CommonResponse<GroupStatDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetGroupStatsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<GroupStatDto>> Handle(
            GetGroupStatsQuery request,
            CancellationToken cancellationToken
        )
        {
            var groups = await _unitOfWork.GroupRepository.GetAllAsync();

            var groupStatDto = new GroupStatDto
            {
                TotalGroup = groups.Count(),
                TotalStudent = groups.Sum(group => group.MembersCount),
                MeanGroup = groups.Sum(group => group.Capacity) / (float)groups.Count(),
            };

            return CommonResponse<GroupStatDto>.Success(groupStatDto);
        }
    }
}

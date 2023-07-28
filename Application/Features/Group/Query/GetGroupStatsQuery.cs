using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;

using AutoMapper;

using MediatR;

namespace Application.Features.Group.Query
{
    public class GetGroupStatsQuery : IRequest<CommonResponse<GroupStatDto>> { }

    public class GetGroupStatsQueryHandler
        : IRequestHandler<GetGroupStatsQuery, CommonResponse<GroupStatDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetGroupStatsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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
                TotalStudent = CalculateTotalStudents(groups),
                MeanGroup = CalculateMeanGroupCapacity(groups)
            };

            return CommonResponse<GroupStatDto>.Success(groupStatDto);
        }

        private static int CalculateTotalStudents(IEnumerable<Domain.Group> groups)
        {
            int totalStudents = 0;
            foreach (var group in groups)
            {
                totalStudents += group.MembersCount;
            }
            return totalStudents;
        }

        private static int CalculateMeanGroupCapacity(IEnumerable<Domain.Group> groups)
        {
            if (!groups.Any())
            {
                return 0;
            }

            int totalGroupsCapacity = 0;
            foreach (var group in groups)
            {
                totalGroupsCapacity += group.Capacity;
            }
            return totalGroupsCapacity / groups.Count();
        }
    }
}

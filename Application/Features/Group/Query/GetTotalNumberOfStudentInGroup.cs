using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.Group.Query
{
    public class GetTotalNumberOfStudentInGroupQuery : IRequest<CommonResponse<int>> { }

    public class GetTotalNumberOfStudentInGroupQueryHandler
        : IRequestHandler<GetTotalNumberOfStudentInGroupQuery, CommonResponse<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTotalNumberOfStudentInGroupQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<int>> Handle(
            GetTotalNumberOfStudentInGroupQuery request,
            CancellationToken cancellationToken
        )
        {
            var groups = await _unitOfWork.GroupRepository.GetAllAsync();

            // Calculate the total number of students across all groups
            int totalMembersCount = groups.Sum(g => g.MembersCount);

            return CommonResponse<int>.Success(totalMembersCount);
        }
    }
}

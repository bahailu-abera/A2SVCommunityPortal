using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Groups.Queries
{
    public class GetTotalNumberOfStudentInGroupQuery : IRequest<CommonResponse<int>> { }

    public class GetTotalNumberOfStudentInGroupQueryHandler
        : IRequestHandler<GetTotalNumberOfStudentInGroupQuery, CommonResponse<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTotalNumberOfStudentInGroupQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.Group.Query
{
    public class GetTotalGroupsQuery : IRequest<CommonResponse<int>> { }

    public class GetTotalGroupsQueryHandler
        : IRequestHandler<GetTotalGroupsQuery, CommonResponse<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTotalGroupsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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

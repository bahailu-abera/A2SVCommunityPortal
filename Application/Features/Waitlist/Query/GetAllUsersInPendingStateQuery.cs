using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Auth.Dto;

using AutoMapper;

using Domain.Common;

using MediatR;

namespace Application.Features.Waitlists.Query
{
    public class GetAllUsersInPendingStateQuery
        : IRequest<CommonResponse<PaginatedList<UserInWaitlistDto>>>
    {
        public string SearchTerm { get; set; } = "";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class GetAllUsersInPendingStateQueryHandler
        : IRequestHandler<
            GetAllUsersInPendingStateQuery,
            CommonResponse<PaginatedList<UserInWaitlistDto>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllUsersInPendingStateQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<PaginatedList<UserInWaitlistDto>>> Handle(
            GetAllUsersInPendingStateQuery request,
            CancellationToken cancellationToken
        )
        {
            var usersInWaitList = await _unitOfWork.WaitlistRepository.GetAllPendingUsers(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                request.SearchTerm
            );

            return CommonResponse<PaginatedList<UserInWaitlistDto>>.Success(usersInWaitList);
        }
    }
}

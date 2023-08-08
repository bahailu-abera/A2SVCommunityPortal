using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Auth.Dtos;

using Domain.Common;

using MediatR;

namespace Application.Features.Waitlists.Queries
{
    public class GetAllWaitlistQuery : IRequest<CommonResponse<PaginatedList<UserInWaitlistDto>>>
    {
        public string SearchTerm { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class GetAllWaitlistQueryHandler
        : IRequestHandler<GetAllWaitlistQuery, CommonResponse<PaginatedList<UserInWaitlistDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllWaitlistQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<PaginatedList<UserInWaitlistDto>>> Handle(
            GetAllWaitlistQuery request,
            CancellationToken cancellationToken
        )
        {
            var waitlist = await _unitOfWork.WaitlistRepository.GetAllPendingUsers(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                searchTerm: request.SearchTerm
            );

            return CommonResponse<PaginatedList<UserInWaitlistDto>>.Success(waitlist);
        }
    }
}

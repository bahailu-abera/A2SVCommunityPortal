using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Auth.Dto;

using AutoMapper;

using Domain.Common;

using MediatR;

namespace Application.Features.Waitlists.Query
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
        private readonly IMapper _mapper;

        public GetAllWaitlistQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<PaginatedList<UserInWaitlistDto>>> Handle(
            GetAllWaitlistQuery request,
            CancellationToken cancellationToken
        )
        {
            //TODO: Add validation such as pagesize limit

            var waitlist = await _unitOfWork.WaitlistRepository.GetAllPendingUsers(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                searchTerm: request.SearchTerm
            );

            return CommonResponse<PaginatedList<UserInWaitlistDto>>.Success(waitlist);
        }
    }
}

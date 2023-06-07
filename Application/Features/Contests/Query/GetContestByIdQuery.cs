using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Contests.Query
{
    public class GetContestByIdQuery:IRequest<CommonResponse<ContestDto>>
    {
        public long Id { get; set; }
    }

    public class GetContestByIdQueryHandler : IRequestHandler<GetContestByIdQuery, CommonResponse<ContestDto>>
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public GetContestByIdQueryHandler(IAppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<CommonResponse<ContestDto>> Handle(GetContestByIdQuery request, CancellationToken cancellationToken)
        {
            var contest = await _context.Contests.FindAsync(request.Id);
            var result = _mapper.Map<ContestDto>(contest);
            return CommonResponse<ContestDto>.Success(result);
        }
    }
}

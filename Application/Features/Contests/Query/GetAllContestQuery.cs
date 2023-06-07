using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Contests.Query
{
    public class GetAllContestQuery:IRequest<CommonResponse<List<ContestDto>>>
    {
    }

    public class GetAllContestQueryHandler : IRequestHandler<GetAllContestQuery, CommonResponse<List<ContestDto>>>
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public GetAllContestQueryHandler(IAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public Task<CommonResponse<List<ContestDto>>> Handle(GetAllContestQuery request, CancellationToken cancellationToken)
        {
            var contest = _context.Contests.ToList();

            var result = _mapper.Map<List<ContestDto>>(contest);
            return Task.Run(()=>CommonResponse<List<ContestDto>>.Success(result));
        }
    }
}
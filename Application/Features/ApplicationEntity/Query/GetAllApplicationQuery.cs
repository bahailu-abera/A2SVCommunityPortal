using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.ApplicationEntity.Query
{
    public class GetAllApplicationQuery : IRequest<CommonResponse<List<ApplicationDto>>>
    {

    }

    public class GetAllApplicationQueryHandler : IRequestHandler<GetAllApplicationQuery, CommonResponse<List<ApplicationDto>>>
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public GetAllApplicationQueryHandler(IAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public Task<CommonResponse<List<ApplicationDto>>> Handle(GetAllApplicationQuery request, CancellationToken cancellationToken)
        {
            var application = _context.Applications.ToList();

            var result = _mapper.Map<List<ApplicationDto>>(application);
            return Task.Run(() => CommonResponse<List<ApplicationDto>>.Success(result));
        }
    }


}
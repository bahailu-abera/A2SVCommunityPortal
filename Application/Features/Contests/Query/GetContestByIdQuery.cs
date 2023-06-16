using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Contests.Query
{
    public class GetContestByIdQuery : IRequest<CommonResponse<ContestDto>>
    {
        public long Id { get; set; }
    }

    public class GetContestByIdQueryHandler : IRequestHandler<GetContestByIdQuery, CommonResponse<ContestDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContestByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<ContestDto>> Handle(GetContestByIdQuery request, CancellationToken cancellationToken)
        {
            var contest = await _unitOfWork.ContestsRepo.GetContestWithStandings(request.Id);
            if (contest == null)
            {
                return null;
            }
            var result = _mapper.Map<ContestDto>(contest);
            return CommonResponse<ContestDto>.Success(result);
        }
    }
}

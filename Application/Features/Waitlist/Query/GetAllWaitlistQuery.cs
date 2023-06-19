using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlist.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Waitlist.Query
{
    public class GetAllWaitlistQuery : IRequest<CommonResponse<List<WaitlistDto>>>
    {
    }

    public class GetAllWaitlistQueryHandler : IRequestHandler<GetAllWaitlistQuery, CommonResponse<List<WaitlistDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllWaitlistQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<WaitlistDto>>> Handle(GetAllWaitlistQuery request, CancellationToken cancellationToken)
        {
            var waitlist = await _unitOfWork.WaitlistRepo.GetAllAsync();
            var result = _mapper.Map<List<WaitlistDto>>(waitlist);
            return CommonResponse<List<WaitlistDto>>.Success(result);
        }
    }
}
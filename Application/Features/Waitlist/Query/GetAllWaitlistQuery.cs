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
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _mapper;

        public GetAllWaitlistQueryHandler(IUnitOfWork unitofwork, IMapper mapper)
        {
            _unitofwork = unitofwork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<WaitlistDto>>> Handle(GetAllWaitlistQuery request, CancellationToken cancellationToken)
        {
            var waitlist = await _unitofwork.WaitlistRepo.GetAllAsync();

            var result = _mapper.Map<List<WaitlistDto>>(waitlist);
            return CommonResponse<List<WaitlistDto>>.Success(result);

        }
    }


}
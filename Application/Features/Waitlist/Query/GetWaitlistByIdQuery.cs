using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlist.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Waitlist.Query
{
    public class GetWaitlistByIdQuery : IRequest<CommonResponse<WaitlistDto>>
    {

        public long Id { get; set; }
    }

    public class GetWaitlistByIdQueryHandler : IRequestHandler<GetWaitlistByIdQuery, CommonResponse<WaitlistDto>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitofwork;
        public GetWaitlistByIdQueryHandler(IUnitOfWork unitofwork, IMapper mapper)
        {
            _unitofwork = unitofwork;
            _mapper = mapper;

        }

        public async Task<CommonResponse<WaitlistDto>> Handle(GetWaitlistByIdQuery request, CancellationToken cancellationToken)
        {
            var waitlist = await _unitofwork.WaitlistRepo.GetByIdAsync(request.Id);
            var result = _mapper.Map<WaitlistDto>(waitlist);

            return CommonResponse<WaitlistDto>.Success(result);
        }
    }
}
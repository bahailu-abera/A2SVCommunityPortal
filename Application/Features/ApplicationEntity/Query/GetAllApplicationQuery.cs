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
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _mapper;

        public GetAllApplicationQueryHandler(IUnitOfWork unitofwork, IMapper mapper)
        {
            _unitofwork = unitofwork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<List<ApplicationDto>>> Handle(GetAllApplicationQuery request, CancellationToken cancellationToken)
        {
            var application = await _unitofwork.ApplicationRepo.GetAllAsync();

            var result = _mapper.Map<List<ApplicationDto>>(application);
            return CommonResponse<List<ApplicationDto>>.Success(result);

        }
    }


}
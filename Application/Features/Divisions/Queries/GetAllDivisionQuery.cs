using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Dtos;
using AutoMapper;

using MediatR;

namespace Application.Features.Divisions.Queries
{
    public class GetAllDivisionQuery : IRequest<CommonResponse<List<DivisionDto>>> { }

    public class GetAllDivisionQueryHandler
        : IRequestHandler<GetAllDivisionQuery, CommonResponse<List<DivisionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllDivisionQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<DivisionDto>>> Handle(
            GetAllDivisionQuery request,
            CancellationToken cancellationToken
        )
        {
            var division = await _unitOfWork.DivisionsRepository.GetAllAsync();

            var result = _mapper.Map<List<DivisionDto>>(division);
            return CommonResponse<List<DivisionDto>>.Success(result);
        }
    }
}

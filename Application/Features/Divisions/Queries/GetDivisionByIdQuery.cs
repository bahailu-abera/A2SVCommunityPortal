using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Dtos;
using AutoMapper;

using MediatR;

namespace Application.Features.Divisions.Queries
{
    public class GetDivisionByIdQuery : IRequest<CommonResponse<DivisionDto>>
    {
        public int Id { get; set; }
    }

    public class GetDivisionByIdQueryHandler
        : IRequestHandler<GetDivisionByIdQuery, CommonResponse<DivisionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetDivisionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<DivisionDto>> Handle(
            GetDivisionByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var division = await _unitOfWork.DivisionsRepository.GetByIdAsync(request.Id);
            var result = _mapper.Map<DivisionDto>(division);
            return CommonResponse<DivisionDto>.Success(result);
        }
    }
}

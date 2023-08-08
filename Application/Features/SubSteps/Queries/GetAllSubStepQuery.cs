using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.SubSteps.Queries
{
    public class GetAllSubStepQuery : IRequest<CommonResponse<List<SubStepDto>>> { }

    public class GetAllSubStepQueryHandler
        : IRequestHandler<GetAllSubStepQuery, CommonResponse<List<SubStepDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllSubStepQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<SubStepDto>>> Handle(
            GetAllSubStepQuery request,
            CancellationToken cancellationToken
        )
        {
            var subSteps = await _unitOfWork.SubStepRepository.GetAllAsync();

            var sortedSubSteps = subSteps.OrderBy(s => s.Order).ToList();

            var result = _mapper.Map<List<SubStepDto>>(sortedSubSteps);
            return CommonResponse<List<SubStepDto>>.Success(result);
        }
    }
}

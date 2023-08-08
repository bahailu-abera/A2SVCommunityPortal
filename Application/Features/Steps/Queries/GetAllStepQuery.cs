using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Steps.Queries
{
    public class GetAllStepQuery : IRequest<CommonResponse<List<StepDto>>> { }

    public class GetAllStepQueryHandler
        : IRequestHandler<GetAllStepQuery, CommonResponse<List<StepDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllStepQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<StepDto>>> Handle(
            GetAllStepQuery request,
            CancellationToken cancellationToken
        )
        {
            var steps = await _unitOfWork.StepRepository.GetAllStepsWithSubStepsAsync();

            var sortedSteps = steps.OrderBy(s => s.Order).ToList();

            var result = _mapper.Map<List<StepDto>>(sortedSteps);

            foreach (var step in result)
            {
                step.SubSteps = step.SubSteps.OrderBy(s => s.Order).ToList();
            }

            return CommonResponse<List<StepDto>>.Success(result);
        }
    }
}

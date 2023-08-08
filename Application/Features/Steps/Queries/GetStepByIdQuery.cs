using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Steps.Queries
{
    public class GetStepByIdQuery : IRequest<CommonResponse<StepDto>>
    {
        public long Id { get; set; }
    }

    public class GetStepByIdQueryHandler
        : IRequestHandler<GetStepByIdQuery, CommonResponse<StepDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetStepByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<StepDto>> Handle(
            GetStepByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var step = await _unitOfWork.StepRepository.GetByIdWithSubStepsAsync(request.Id);

            if (step is null)
            {
                return null;
            }

            var sortedSubSteps = step.SubSteps.OrderBy(s => s.Order).ToList();

            step.SubSteps = sortedSubSteps;

            var result = _mapper.Map<StepDto>(step);

            return CommonResponse<StepDto>.Success(result);
        }
    }
}

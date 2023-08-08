using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.SubSteps.Queries
{
    public class GetSubStepByIdQuery : IRequest<CommonResponse<SubStepDto>>
    {
        public long Id { get; set; }
    }

    public class GetSubStepByIdQueryHandler
        : IRequestHandler<GetSubStepByIdQuery, CommonResponse<SubStepDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSubStepByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<SubStepDto>> Handle(
            GetSubStepByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var subStep = await _unitOfWork.SubStepRepository.GetByIdAsync(request.Id);

            if (subStep is null)
            {
                return null;
            }

            var result = _mapper.Map<SubStepDto>(subStep);
            return CommonResponse<SubStepDto>.Success(result);
        }
    }
}

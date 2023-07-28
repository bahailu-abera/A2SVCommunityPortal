using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.Group.Query
{
    public class GetMeanGroupCapacityQuery : IRequest<CommonResponse<float>> { }

    public class GetMeanGroupCapacityQueryHandler
        : IRequestHandler<GetMeanGroupCapacityQuery, CommonResponse<float>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetMeanGroupCapacityQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<float>> Handle(
            GetMeanGroupCapacityQuery request,
            CancellationToken cancellationToken
        )
        {
            var groups = await _unitOfWork.GroupRepository.GetAllAsync();

            int totalGroups = groups.Count();
            int totalCapacity = groups.Sum(g => g.Capacity);

            // Calculate the average group capacity
            int averageCapacity = totalGroups != 0 ? totalCapacity / totalGroups : 0;

            return CommonResponse<float>.Success(averageCapacity);
        }
    }
}

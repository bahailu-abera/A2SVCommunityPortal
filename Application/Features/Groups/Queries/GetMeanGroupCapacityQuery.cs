using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Groups.Queries
{
    public class GetMeanGroupCapacityQuery : IRequest<CommonResponse<float>> { }

    public class GetMeanGroupCapacityQueryHandler
        : IRequestHandler<GetMeanGroupCapacityQuery, CommonResponse<float>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetMeanGroupCapacityQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

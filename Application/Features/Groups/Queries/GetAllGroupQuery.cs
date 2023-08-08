using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dtos;

using AutoMapper;

using MediatR;

namespace Application.Features.Groups.Queries
{
    public class GetAllGroupQuery : IRequest<CommonResponse<List<GroupDto>>> { }

    public class GetAllGroupQueryHandler
        : IRequestHandler<GetAllGroupQuery, CommonResponse<List<GroupDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllGroupQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<GroupDto>>> Handle(
            GetAllGroupQuery request,
            CancellationToken cancellationToken
        )
        {
            var group = await _unitOfWork.GroupRepository.GetAllAsync();

            var result = _mapper.Map<List<GroupDto>>(group);

            return CommonResponse<List<GroupDto>>.Success(result);
        }
    }
}

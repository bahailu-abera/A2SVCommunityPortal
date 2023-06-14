using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Groups.Query
{
    public class GetGroupByIdQuery : IRequest<CommonResponse<GroupDto>>
    {
        public long Id { get; set; }
    }

    public class GetGroupByIdQueryHandler : IRequestHandler<GetGroupByIdQuery, CommonResponse<GroupDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetGroupByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<GroupDto>> Handle(GetGroupByIdQuery request, CancellationToken cancellationToken)
        {
            var group = await _unitOfWork.GroupRepo.GetByIdAsync(request.Id);
            var result = _mapper.Map<GroupDto>(group);
            return CommonResponse<GroupDto>.Success(result);
        }
    }
}

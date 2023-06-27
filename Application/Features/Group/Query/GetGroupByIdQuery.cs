using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Profile.DTOs;
using AutoMapper;
using MediatR;

namespace Application.Features.Group.Query
{
    public class GetGroupByIdQuery : IRequest<CommonResponse<GroupDetailDto>>
    {
        public long Id { get; set; }
    }

    public class GetGroupByIdQueryHandler : IRequestHandler<GetGroupByIdQuery, CommonResponse<GroupDetailDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetGroupByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<GroupDetailDto>> Handle(GetGroupByIdQuery request,
            CancellationToken cancellationToken)
        {
            var group = await _unitOfWork.GroupRepo.GetByIdAsync(request.Id);
            var groupMembers = await _unitOfWork.GroupRepo.GetMembersOfGroup(request.Id);
            var result = _mapper.Map<GroupDetailDto>(group);
            result.Members = groupMembers.ConvertAll(member => _mapper.Map<UserProfileDto>(member));
            return CommonResponse<GroupDetailDto>.Success(result);
        }
    }
}
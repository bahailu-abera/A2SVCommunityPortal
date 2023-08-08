using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dtos;
using Application.Features.Groups.Dtos.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Groups.Commands
{
    public class UpdateGroupCommand : IRequest<CommonResponse<GroupDto>>
    {
        public UpdateGroupDto Group { get; set; }
    }

    public class UpdateGroupCommandHandler
        : IRequestHandler<UpdateGroupCommand, CommonResponse<GroupDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateGroupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<GroupDto>> Handle(
            UpdateGroupCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateGroupDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(request.Group, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommonResponse<GroupDto>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var old_group = await _unitOfWork.GroupRepository.GetGroupByNameAsync(request.Group.Name);

            if (old_group != null && old_group.Id != request.Group.Id)
            {
                return CommonResponse<GroupDto>.FailureWithError(
                    "Group with this name already exists",
                    new { Name = "Group with this name already exists" }
                );
            }

            var group = await _unitOfWork.GroupRepository.GetByIdAsync(request.Group.Id);

            _mapper.Map(request.Group, group);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<GroupDto>.Failure("Error while saving changes");
            }

            return CommonResponse<GroupDto>.Success(_mapper.Map<GroupDto>(group));
        }
    }
}

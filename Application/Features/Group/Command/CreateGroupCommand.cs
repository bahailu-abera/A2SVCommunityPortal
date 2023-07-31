using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Group.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Group.Command
{
    public class CreateGroupCommand : IRequest<CommonResponse<GroupDto>>
    {
        public CreateGroupDto Group { get; set; }
    }

    public class CreateGroupCommandHandler
        : IRequestHandler<CreateGroupCommand, CommonResponse<GroupDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateGroupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<GroupDto>> Handle(
            CreateGroupCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateGroupDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(request.Group, cancellationToken);
            if (!validationResult.IsValid)
            {
                return CommonResponse<GroupDto>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var old_group = await _unitOfWork.GroupRepository.GetGroupByName(request.Group.Name);
            if (old_group != null)
            {
                return CommonResponse<GroupDto>.FailureWithError(
                    "Group with this name already exists",
                    new { Name = "Group with this name already exists" }
                );
            }

            var group = _mapper.Map<Domain.Group>(request.Group);
            await _unitOfWork.GroupRepository.AddAsync(group);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<GroupDto>.Failure("Error while saving changes");
            }

            return CommonResponse<GroupDto>.Success(_mapper.Map<GroupDto>(group));
        }
    }
}

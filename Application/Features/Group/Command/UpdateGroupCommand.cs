using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dto;
using Application.Features.Groups.Dto.Validators;
using AutoMapper;
using MediatR;

namespace Application.Features.Groups.Command
{
    public class UpdateGroupCommand:IRequest<CommonResponse<Unit>>
    {
        public UpdateGroupDto Group { get; set; }
    }
    
    public class UpdateGroupCommandHandler : IRequestHandler<UpdateGroupCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateGroupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateGroupDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Group, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Errors);

            var group = await _unitOfWork.GroupRepo.GetByIdAsync(request.Group.Id);
            if (group == null) return null;

            _mapper.Map(request.Group, group); 

            if (await _unitOfWork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);

        }
    }
}

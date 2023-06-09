using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dto;
using Application.Features.Groups.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Groups.Command
{
    public class CreateGroupCommand:IRequest<CommonResponse<long>>
    {
        public CreateGroupDto Group { get; set; }
    }

    public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateGroupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateGroupDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Group, cancellationToken);
            if (!validationResult.IsValid) return  CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);
            
            var group = _mapper.Map<Group>(request.Group);
            await _unitOfWork.GroupRepo.AddAsync(group);

           if (await _unitOfWork.SaveAsync() == 0) 
                return CommonResponse<long>.Failure("Error while saving changes");

            return CommonResponse<long>.Success(group.Id);

        }
    }

}

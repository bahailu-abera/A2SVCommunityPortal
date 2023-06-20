using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto;
using Application.Features.Group.Dto.Validators;
using AutoMapper;
using Domain.Common;
using MediatR;

namespace Application.Features.Group.Command;

public class AutoFillMembersCommand : IRequest<CommonResponse<Unit>>
{
    public AutoFillMembersDto AutoFillMembersDto { get; set; }
}

public class AutoFillMembersCommandHandler : IRequestHandler<AutoFillMembersCommand, CommonResponse<Unit>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AutoFillMembersCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CommonResponse<Unit>> Handle(AutoFillMembersCommand request, CancellationToken cancellationToken)
    {
        var validator = new AutoFillMembersDtoValidator(_unitOfWork);
        var validationResult = await validator.ValidateAsync(request.AutoFillMembersDto, cancellationToken);
        if (!validationResult.IsValid) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Errors);

        var group = await _unitOfWork.GroupRepo.GetByIdAsync(request.AutoFillMembersDto.Id);

        var waitlists = (await _unitOfWork.WaitlistRepo.GetAllAsync())
            .Where(waitlist => waitlist.Status == WaitlistStatus.Pending)
            .OrderBy(waitlist => waitlist.DateCreated)
            
            .Take(group.Capacity - group.MembersCount);

        foreach (var waitlist in waitlists)
        {
            await _unitOfWork.GroupRepo.AssignGroup(request.AutoFillMembersDto.Id, waitlist.AppUserId);
        }

        if (await _unitOfWork.SaveAsync() == 0)
            return CommonResponse<Unit>.Failure("Error while saving changes");

        return CommonResponse<Unit>.Success(new Unit());
    }
}


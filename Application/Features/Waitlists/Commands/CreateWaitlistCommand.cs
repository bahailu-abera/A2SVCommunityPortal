using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Dtos;
using Application.Features.Waitlists.Dtos.Validators;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Waitlists.Commands
{
    public class CreateWaitlistCommand : IRequest<CommonResponse<long>>
    {
        public CreateWaitlistDto Waitlist { get; set; }
    }

    public class CreateWaitlistCommandHandler
        : IRequestHandler<CreateWaitlistCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateWaitlistCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateWaitlistCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateWaitlistDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Waitlist,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError("Validation failed", validationResult);
            }

            var userProfile = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(
                request.Waitlist.AppUserId
            );
            if (userProfile == null)
            {
                return CommonResponse<long>.Failure("User not found");
            }
            // Check if the user is already in the waitlist
            var existingWaitlist = await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(
                userProfile.AppUserId
            );
            if (existingWaitlist != null)
            {
                return CommonResponse<long>.Failure("User is already in the waitlist");
            }

            var waitlist = _mapper.Map<Waitlist>(request.Waitlist);
            waitlist.AppUserId = userProfile.AppUserId;
            await _unitOfWork.WaitlistRepository.AddAsync(waitlist);
            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(waitlist.Id);
        }
    }
}

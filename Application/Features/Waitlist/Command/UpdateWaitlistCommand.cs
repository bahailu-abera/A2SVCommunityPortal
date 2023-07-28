using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Dto;
using Application.Features.Waitlists.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Waitlists.Command
{
    public class UpdateWaitlistCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateWaitlistDto Waitlist { get; set; }
    }

    public class UpdateWaitlistCommandHandler
        : IRequestHandler<UpdateWaitlistCommand, CommonResponse<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitofwork;

        public UpdateWaitlistCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitofwork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateWaitlistCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateWaitlistDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Waitlist,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult);
            }

            var waitlist = await _unitofwork.WaitlistRepository.GetByIdAsync(request.Waitlist.Id);
            if (waitlist == null)
            {
                return null;
            }

            _mapper.Map(request.Waitlist, waitlist);

            if (await _unitofwork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

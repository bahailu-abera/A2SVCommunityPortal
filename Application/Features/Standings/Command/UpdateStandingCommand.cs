using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Dto;
using Application.Features.Standings.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Standings.Command
{
    public class UpdateStandingCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateStandingDto Standing { get; set; }
    }

    public class UpdateStandingCommandHandler
        : IRequestHandler<UpdateStandingCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateStandingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateStandingCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateStandingDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Standing,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var standing = await _unitOfWork.StandingsRepository.GetByIdAsync(request.Standing.Id);
            if (standing == null)
            {
                return null;
            }

            _mapper.Map(request.Standing, standing);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

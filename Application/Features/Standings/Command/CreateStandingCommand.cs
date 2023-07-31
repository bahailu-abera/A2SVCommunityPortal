using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Dto;
using Application.Features.Standings.Dto.Validators;

using AutoMapper;

using Domain;

using MediatR;

namespace Application.Features.Standings.Command
{
    public class CreateStandingCommand : IRequest<CommonResponse<long>>
    {
        public CreateStandingDto Standing { get; set; }
    }

    public class CreateStandingCommandHandler
        : IRequestHandler<CreateStandingCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateStandingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateStandingCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateStandingDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Standing,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var user = await _unitOfWork.UserProfileRepository.GetByUserIdAsync(
                request.Standing.UserId
            );
            if (user == null)
            {
                return CommonResponse<long>.Failure("user not found");
            }
            var standing = _mapper.Map<Standing>(request.Standing);
            bool isContestExit = await _unitOfWork.ContestsRepository.Exists(standing.ContestId);
            if (!isContestExit)
            {
                return CommonResponse<long>.Failure("Contest not found");
            }
            await _unitOfWork.StandingsRepository.AddAsync(standing);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(standing.Id);
        }
    }
}

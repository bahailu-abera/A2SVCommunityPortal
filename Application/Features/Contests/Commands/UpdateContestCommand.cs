using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;
using Application.Features.Contests.Dtos.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Contests.Commands
{
    public class UpdateContestCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateContestDto Contest { get; set; }
    }

    public class UpdateContestCommandHandler
        : IRequestHandler<UpdateContestCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateContestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateContestCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateContestDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Contest,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var contest = await _unitOfWork.ContestsRepository.GetByIdAsync(request.Contest.Id);

            if (contest == null)
            {
                return null;
            }

            _mapper.Map(request.Contest, contest);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

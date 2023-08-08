using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;
using Application.Features.Contests.Dtos.Validators;

using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Contests.Commands
{
    public class CreateContestCommand : IRequest<CommonResponse<long>>
    {
        public CreateContestDto Contest { get; set; }
    }

    public class CreateContestCommandHandler
        : IRequestHandler<CreateContestCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateContestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateContestCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateContestDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Contest,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var contest = _mapper.Map<Contest>(request.Contest);
            await _unitOfWork.ContestsRepository.AddAsync(contest);

            var users = _unitOfWork.UserManager.Users.ToList();

            foreach (var user in users)
            {
                await NotifyAsync(contest, user.Id);
            }

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(contest.Id);
        }

        public async Task NotifyAsync(Contest contest, string userId)
        {
            var notification = new ContestCreatedNotification(contest)
            {
                UserId = userId
            };

            await _unitOfWork.NotificationRepository.AddAsync(notification);
        }
    }
}

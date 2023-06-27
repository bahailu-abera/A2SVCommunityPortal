using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using Application.Features.Contests.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Contests.Command
{
    public class CreateContestCommand : IRequest<CommonResponse<long>>
    {
        public CreateContestDto Contest { get; set; }
    }


    public class CreateContestCommandHandler : IRequestHandler<CreateContestCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateContestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateContestCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateContestDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Contest, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);

            var contest = _mapper.Map<Contest>(request.Contest);
            await _unitOfWork.ContestsRepo.AddAsync(contest);

            if (await _unitOfWork.SaveAsync() == 0)
                return CommonResponse<long>.Failure("Error while saving changes");

            var users = _unitOfWork.UserManager.Users.ToList();

            foreach(var user in users)
            {
                var notification = new Notification()
                {
                    Title = "Contest Created",
                    UserId = user.Id,
                    Content = contest.Description +$" \n Contest Date: {contest.Date}"
                };

                await _unitOfWork.NotificationRepo.AddAsync(notification);

            }

            await _unitOfWork.SaveAsync();

            return CommonResponse<long>.Success(contest.Id);

        }
    }

}

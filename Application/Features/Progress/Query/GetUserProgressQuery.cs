using Application.Common;
using Application.Common.Exceptions;
using Application.Contracts.Infrastructure;
using Application.Contracts.Persistence;
using Application.Features.Progress.Dto;

using AutoMapper;

using Domain;
using Domain.Common;

using MediatR;

namespace Application.Features.Progress.Query
{
    public class GetUserProgressQuery : IRequest<CommonResponse<List<StepProgressDto>>>
    {
        public string AppUserId { get; set; }
    }

    public class GetUserProgressQueryHandler
        : IRequestHandler<GetUserProgressQuery, CommonResponse<List<StepProgressDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISubStepConstraintSpecificationEvaluator _evaluator;

        public GetUserProgressQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ISubStepConstraintSpecificationEvaluator evaluator
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _evaluator = evaluator;
        }

        public async Task<CommonResponse<List<StepProgressDto>>> Handle(
            GetUserProgressQuery request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.UserManager.FindByIdAsync(request.AppUserId);
            if (user == null)
            {
                throw new BadRequestException("User not found");
            }

            var userWaitlist = await _unitOfWork.WaitlistRepository.GetWaitlistByUserIdAsync(
                request.AppUserId
            );
            var userInfo = new QueryableUserInfo
            {
                NumberOfContestsParticipatedIn =
                    _unitOfWork.StandingsRepository.GetStandingsCountByUserId(request.AppUserId),
                IsProfileComplete = await _unitOfWork.UserProfileRepository.DoesUserMeetCriteria(
                    request.AppUserId
                ),
                IsInWaitList = userWaitlist != null,
                IsAcceptedInWaitList = userWaitlist is { Status: WaitlistStatus.Accepted },
            };

            var steps = await _unitOfWork.StepRepository.GetAllStepsWithSubStepsAsync();

            var stepsProgress = (
                await Task.WhenAll(
                    steps.Select(
                        async step =>
                            new StepProgressDto()
                            {
                                Id = step.Id,
                                Order = step.Order,
                                StepName = step.StepName,
                                Description = step.Description,
                                isCompleted = false,
                                SubSteps = (
                                    await Task.WhenAll(
                                        step.SubSteps.Select(
                                            async subStep =>
                                                new SubStepProgressDto()
                                                {
                                                    Id = subStep.Id,
                                                    SubStepName = subStep.SubStepName,
                                                    Order = subStep.Order,
                                                    MainStepId = subStep.MainStepId,
                                                    Description = subStep.Description,
                                                    IsCompleted = await _evaluator.EvaluateAsync(
                                                        subStep.ConstraintSpecification,
                                                        userInfo
                                                    )
                                                }
                                        )
                                    )
                                ).ToList()
                            }
                    )
                )
            ).ToList();

            stepsProgress.ForEach(
                step => step.isCompleted = step.SubSteps.All(subStep => subStep.IsCompleted)
            );
            return CommonResponse<List<StepProgressDto>>.Success(stepsProgress);
        }
    }
}

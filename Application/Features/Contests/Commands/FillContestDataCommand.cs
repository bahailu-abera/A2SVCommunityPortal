using Application.Common;
using Application.Contracts.Infrastructure;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos.Validators;
using Domain.Entities;
using MediatR;

namespace Application.Features.Contests.Commands
{
    public class FillContestDataCommand : IRequest<CommonResponse<bool>>
    {
        public long Id { get; set; }
    }

    public class FillContestDataCommandHandler
        : IRequestHandler<FillContestDataCommand, CommonResponse<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IContestParser _contestParser;

        public FillContestDataCommandHandler(IUnitOfWork unitOfWork, IContestParser contestParser)
        {
            _unitOfWork = unitOfWork;
            _contestParser = contestParser;
        }

        public async Task<CommonResponse<bool>> Handle(
            FillContestDataCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new FillContestDataCommandValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommonResponse<bool>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var contest = await _unitOfWork.ContestsRepository.GetByIdAsync(request.Id);

            ContestParsed data;

            try
            {
                data = await _contestParser.GetContestAsync(contest.GymId);
            }
            catch (Exception)
            {
                return CommonResponse<bool>.Failure("Error happened while parsing contest data");
            }

            // Add questions to the database
            await AddQuestionsToDatabaseAsync(contest, data.Problems);

            // Add standings to the database
            await AddStandingsToDatabaseAsync(contest, data.Standings);

            // Add submissions to the database
            await AddSubmissionsToDatabaseAsync(contest, data.Submissions);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<bool>.Failure("Error while saving changes");
            }

            return CommonResponse<bool>.Success(true);
        }

        public async Task AddQuestionsToDatabaseAsync(Contest contest, List<string> problems)
        {
            foreach (string problem in problems)
            {
                await _unitOfWork.QuestionsRepository.AddAsync(
                    new Question() { Contest = contest, Name = problem }
                );
            }
        }

        public async Task AddStandingsToDatabaseAsync(
            Contest contest,
            List<StandingParsed> standings
        )
        {
            foreach (var standing in standings)
            {
                var user = await _unitOfWork.UserProfileRepository.GetUserByCodeforcesHandleAsync(
                    standing.Handle
                );

                if (user != null)
                {
                    await _unitOfWork.StandingsRepository.AddAsync(
                        new Standing()
                        {
                            Rank = standing.Rank,
                            QuestionsSolved = standing.Solved,
                            Contest = contest,
                            User = user,
                        }
                    );
                }
            }
        }

        public async Task AddSubmissionsToDatabaseAsync(
            Contest contest,
            List<SubmissionParsed> submissions
        )
        {
            foreach (var submission in submissions)
            {
                var user = await _unitOfWork.UserProfileRepository.GetUserByCodeforcesHandleAsync(
                    submission.Handle
                );

                if (user == null)
                {
                    continue;
                }

                var q = await _unitOfWork.QuestionsRepository.GetQuestionByNameAndContestId(
                    contest.Id,
                    submission.Problem
                );

                await _unitOfWork.SubmissionRepository.AddAsync(
                    new Submission()
                    {
                        Contest = contest,
                        User = user,
                        Question = q,
                        Link = submission.Link,
                        When = submission.DateTime,
                        Verdict = submission.Verdict,
                    }
                );
            }
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;
using AutoMapper;
using Domain.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Contests.Queries
{
    public class GetContestByIdQuery : IRequest<CommonResponse<ContestDetailDto>>
    {
        public long Id { get; set; }
    }

    public class GetContestByIdQueryHandler
        : IRequestHandler<GetContestByIdQuery, CommonResponse<ContestDetailDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContestByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<ContestDetailDto>> Handle(
            GetContestByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var contest = await _unitOfWork.ContestsRepository.GetContestWithStandingAsync(
                request.Id
            );

            if (contest == null)
            {
                return null;
            }

            var submissions = await _unitOfWork.SubmissionRepository.GetByContestId(contest.Id);

            var result = _mapper.Map<ContestDetailDto>(contest);

            // Number of users that have solved specific question.
            result.QuestionSolverCount = QuestionSolverCount(submissions);

            // Number of people that solved a specific number of questions
            result.UsersCountByQuestionsSolved = UsersCountByQuestionsSolved(contest.Standings);

            // Total number of users joined the contest.
            result.TotalContestants = contest.Standings.Count;

            // Average questions solved per user
            result.MeanQuestionSolved = CalculateMeanQuestionsSolved(contest);

            return CommonResponse<ContestDetailDto>.Success(result);
        }

        public static Dictionary<string, int> QuestionSolverCount(List<Submission> submissions)
        {
            return submissions
                .Where(s => s.Verdict == VerdictStatus.Accepted)
                .GroupBy(s => s.Question.Name)
                .ToDictionary(g => g.Key, g => g.Select(s => s.UserId).Distinct().Count());
        }

        public static Dictionary<int, int> UsersCountByQuestionsSolved(
            ICollection<Standing> standings
        )
        {
            return standings
                .GroupBy(s => s.QuestionsSolved)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public static double CalculateMeanQuestionsSolved(Contest contest)
        {
            int totalContestants = contest.Standings.Count;

            if (totalContestants == 0)
            {
                return 0;
            }

            int sumQuestionsSolved = contest.Standings.Sum(s => s.QuestionsSolved);

            return (double)sumQuestionsSolved / totalContestants;
        }
    }
}

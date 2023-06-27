using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Features.Contests.Query
{
    public class GetContestByIdQuery : IRequest<CommonResponse<ContestDetailDto>>
    {
        public long Id { get; set; }
    }

    public class GetContestByIdQueryHandler : IRequestHandler<GetContestByIdQuery, CommonResponse<ContestDetailDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetContestByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<ContestDetailDto>> Handle(GetContestByIdQuery request, CancellationToken cancellationToken)
        {
            var contest = await _unitOfWork.ContestsRepo.GetContestWithStandings(request.Id);
            
            if (contest == null) return null;
            

            var submissions = await _unitOfWork.SubmissionRepo.GetByContestId(contest.Id);
            
            var set = new HashSet<(string, long)>();
            var groupByQuestion = new Dictionary<string, int>();
            

            foreach (var submission in submissions.Where(submission => submission.Verdict == "Accepted"))
            {
                if (set.Contains((submission.UserId, submission.QuestionId))) continue;
                if (groupByQuestion.ContainsKey(submission.Question.Name))
                    groupByQuestion[submission.Question.Name] += 1;
                else
                    groupByQuestion.Add(submission.Question.Name, 1);
                set.Add((submission.UserId, submission.QuestionId));
            }
           
            var questionSolved = new Dictionary<int, int>();
            foreach (var standing in contest.Standings)
            {
                if(!questionSolved.ContainsKey(standing.QuestionsSolved))
                    questionSolved.Add(standing.QuestionsSolved,0);
                questionSolved[standing.QuestionsSolved] += 1;
            }
            
            var result = _mapper.Map<ContestDetailDto>(contest);

            result.SolversCountForQuestion = groupByQuestion;
            result.UsersCountForNoQuestionSolved = questionSolved;
        
            result.TotalContestants = contest.Standings.Count();
            if (result.TotalContestants != 0)
                result.MeanQuestionSolved = contest.Standings.Sum(standing => standing.QuestionsSolved) / result.TotalContestants;
            else result.MeanQuestionSolved = 0;

            return CommonResponse<ContestDetailDto>.Success(result);
        }
    }
}

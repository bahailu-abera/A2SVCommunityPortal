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
            var groupByQuestion = new Dictionary<string, int>();
            var groupByUser = new Dictionary<string, int>();
            
            foreach (var submission in submissions.Where(submission => submission.Verdict == "Accepted"))
            {
                if (groupByQuestion.ContainsKey(submission.Question.Name))
                    groupByQuestion[submission.Question.Name] += 1;
                else
                    groupByQuestion.Add(submission.Question.Name, 1);

                if (groupByUser.ContainsKey(submission.AppUser.Id))
                    groupByUser[submission.AppUser.Id] += 1;
                else
                    groupByUser.Add(submission.AppUser.Id, 1);
            }

            var questionSolved = new Dictionary<int, int>();
            foreach (var count in groupByUser.Values)
            {
                if(!questionSolved.ContainsKey(count))
                    questionSolved.Add(count,0);
                questionSolved[count] += 1;
            }
            
            var result = _mapper.Map<ContestDetailDto>(contest);

            result.SolversCountForQuestion = groupByQuestion;
            result.UsersCountForNoQuestionSolved = questionSolved;
            return CommonResponse<ContestDetailDto>.Success(result);
        }
    }
}

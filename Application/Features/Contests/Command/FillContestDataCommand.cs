using Application.Common;
using Application.Contracts.Infrastructure;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Contests.Command;

public class FillContestDataCommand: IRequest<CommonResponse<bool>>
{
    public long Id { get; set; }   
}

public class FillContestDataCommandHandler : IRequestHandler<FillContestDataCommand, CommonResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IContestParser _contestParser;
    
    public FillContestDataCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IContestParser contestParser)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _contestParser = contestParser;
    }
    
    public async Task<CommonResponse<bool>> Handle(FillContestDataCommand request, CancellationToken cancellationToken)
    {
        var validator = new FillContestDataCommandValidator(_unitOfWork);
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) return CommonResponse<bool>.FailureWithError("Validation failed", validationResult.Errors);

        var contest = await _unitOfWork.ContestsRepo.GetByIdAsync(request.Id);

        ContestParsed data;
        try
        {
            data = await _contestParser.GetContest(contest.GymId);
        } catch(Exception e)
        {
            return CommonResponse<bool>.Failure("Error happened while parsing contest data");
        }
        
        _unitOfWork.ContestsRepo.DeleteAsync(contest);

        if (await _unitOfWork.SaveAsync() == 0)
            return CommonResponse<bool>.Failure("Error while saving changes");

        // Add questions to the database
        foreach (var problem in data.problems)
        {
            await _unitOfWork.QuestionsRepo.AddAsync(new Question() { Contest = contest, Name = problem });
        }
        
        if (await _unitOfWork.SaveAsync() == 0)
            return CommonResponse<bool>.Failure("Error while saving changes");

        // Add standing to the database
        foreach (var standing in data.standings)
        {
            var user = await _unitOfWork.UserProfileRepository.GetUserByCodeforcesHandle(standing.handle);
            if (user != null)
                await _unitOfWork.StandingsRepo.AddAsync(new Standing() {
                Rank  = standing.rank, 
                QuestionsSolved = standing.solved,
                Contest = contest,     
                User = user
            });
        }
        
        if (await _unitOfWork.SaveAsync() == 0)
            return CommonResponse<bool>.Failure("Error while saving changes");
        
        // Add submissions to the database
        foreach (var submission in data.status)
        {
            var user = await _unitOfWork.UserProfileRepository.GetUserByCodeforcesHandle(submission.handle);
            
            if (user == null) continue;
            
            var q =
                await _unitOfWork.QuestionsRepo.GetQuestionByNameAndContestId(contest.Id, submission.problem);
            
            await _unitOfWork.SubmissionRepo.AddAsync(new Submission()
            {
                Contest = contest,   
                User = user,
                Question = q,
                Link = submission.link,
                When = submission.datetime,
                Verdict = submission.verdict
            });
        }
        
        if (await _unitOfWork.SaveAsync() == 0)
            return CommonResponse<bool>.Failure("Error while saving changes");
        
        return CommonResponse<bool>.Success(true);
    }
}
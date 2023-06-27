using Application.Features.Standings.Dto;

namespace Application.Features.Contests.Dto;

public class ContestDetailDto
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public string Link { get; set; }
    public int MeanQuestionSolved { get; set; }
    public int TotalContestants { get; set; }
    public List<StandingDto> Standings { get; set; }
    public Dictionary<string,int> SolversCountForQuestion { get; set; }
    public Dictionary<int,int> UsersCountForNoQuestionSolved { get; set; }
}
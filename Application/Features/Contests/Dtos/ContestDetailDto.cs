using Application.Features.Standings.Dtos;

namespace Application.Features.Contests.Dtos
{
    public class ContestDetailDto
    {
        public long Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public string Link { get; set; }

        public double MeanQuestionSolved { get; set; }

        public int TotalContestants { get; set; }

        public List<StandingDto> Standings { get; set; }

        // number of users that have solved the Question.
        public Dictionary<string, int> QuestionSolverCount { get; set; }

        // number of users that have solved QuestionsSolved amount.
        public Dictionary<int, int> UsersCountByQuestionsSolved { get; set; }
    }
}

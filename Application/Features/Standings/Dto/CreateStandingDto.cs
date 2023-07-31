namespace Application.Features.Standings.Dto
{
    public class CreateStandingDto : IStandingDto
    {
        public int Rank { get; set; }
        public int QuestionsSolved { get; set; }

        public int ContestId { get; set; }
        public string UserId { get; set; }
    }
}

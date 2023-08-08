namespace Application.Features.Standings.Dtos
{
    public interface IStandingDto
    {
        public int Rank { get; set; }
        public int QuestionsSolved { get; set; }
    }
}

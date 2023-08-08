using Application.Features.Common;

namespace Application.Features.Standings.Dtos
{
    public class StandingDto : BaseDto
    {
        public int Rank { get; set; }
        public int QuestionsSolved { get; set; }
        public int ContestId { get; set; }
        public string UserId { get; set; }
    }
}

using Application.Features.Common;

namespace Application.Features.Standings.Dtos
{
    public class UpdateStandingDto : BaseDto, IStandingDto
    {
        public int Rank { get; set; }
        public int QuestionsSolved { get; set; }
    }
}

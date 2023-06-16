using Application.Features.Standings.Dto;
using Domain;

namespace Application.Features.Contests.Dto
{
    public class ContestDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Link { get; set; }

        public List<StandingDto> Standings { get; set; }

    }
}

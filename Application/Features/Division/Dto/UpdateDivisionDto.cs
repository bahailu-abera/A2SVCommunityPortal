using Application.Features.Common;

namespace Application.Features.Divisions.Dto
{
    public class UpdateDivisionDto : BaseDto, IDivisionDto
    {
        public int Level { get; set; }
    }
}

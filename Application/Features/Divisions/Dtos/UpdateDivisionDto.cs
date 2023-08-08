using Application.Features.Common;

namespace Application.Features.Divisions.Dtos
{
    public class UpdateDivisionDto : BaseDto, IDivisionDto
    {
        public int Level { get; set; }
    }
}

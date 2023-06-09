using Application.Features.Common;

namespace Application.Features.Groups.Dto
{
    public class UpdateGroupDto : BaseDto, IGroupDto
    {
        public string Name { get; set; }
        public List<long> Members { get; set; }
    }
}

using Application.Features.Common;

namespace Application.Features.ApplicationEntities.Dto
{
    public class UpdateApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }
    }
}

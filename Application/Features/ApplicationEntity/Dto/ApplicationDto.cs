using Application.Features.Common;

namespace Application.Features.ApplicationEntities.Dto
{
    public class ApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }
    }
}

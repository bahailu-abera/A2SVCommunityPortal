using Application.Features.Common;

namespace Application.Features.ApplicationEntities.Dtos
{
    public class ApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }
    }
}

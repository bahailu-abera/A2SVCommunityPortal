using Application.Features.Common;

namespace Application.Features.ApplicationEntities.Dtos
{
    public class UpdateApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }
    }
}

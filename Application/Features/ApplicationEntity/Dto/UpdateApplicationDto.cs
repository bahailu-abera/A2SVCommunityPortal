using Application.Features.Common;

namespace Application.Features.ApplicationEntity.Dto
{
    public class UpdateApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }

    }
}
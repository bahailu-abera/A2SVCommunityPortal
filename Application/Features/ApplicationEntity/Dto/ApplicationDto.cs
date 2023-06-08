using Application.Features.Common;


namespace Application.Features.ApplicationEntity.Dto
{
    public class ApplicationDto : BaseDto, IApplicationDto
    {
        public string Status { get; set; }

    }
}
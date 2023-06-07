using Domain.Common;

namespace Application.Features.ApplicationEntity.Dto
{
    public class CreateApplicationDto : IApplicationDto
    {
        public string Status { get; set; }

    }
}
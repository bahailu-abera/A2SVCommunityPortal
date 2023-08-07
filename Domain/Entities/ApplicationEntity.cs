using Domain.Common;

namespace Domain.Entities
{
    public class ApplicationEntity : BaseEntity
    {
        public ApplicationStatus Status { get; set; }
    }
}

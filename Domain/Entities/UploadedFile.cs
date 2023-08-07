using Domain.Common;

namespace Domain.Entities
{
    public class UploadedFile : BaseEntity
    {
        public string Url { get; set; }
        public string Type { get; set; }
        public string PublicId { get; set; }
    }
}

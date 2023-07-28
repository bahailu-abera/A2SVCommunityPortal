using Domain.Common;

namespace Domain
{
    public class UploadedFile : BaseEntity
    {
        public string Url { get; set; }
        public string Type { get; set; }
        public string PublicId { get; set; }
    }
}

#nullable enable
using Domain.Common;

namespace Domain.Entities
{
    public class UserProfile : BaseEntity
    {
#nullable disable warnings
        public string AppUserId { get; set; }
#nullable restore warnings

        public AppUser AppUser { get; set; }

        public string FullName { get; set; }

        public long? AvatarUploadedFileId { get; set; }

        public UploadedFile? ProfilePicture { get; set; }

        public string TelegramUsername { get; set; }

        public string? Country { get; set; }

        public string PhoneNumber { get; set; }

        public string? University { get; set; }

        public string? Department { get; set; }

        public int? GraduationYear { get; set; }

        public string? FavoriteLanguage { get; set; }

        public long? CvUploadedFileId { get; set; }

        public UploadedFile? Cv { get; set; }

        public string? ShortBio { get; set; }

        public string? LeetCodeHandle { get; set; }

        public string? HackerrankHandle { get; set; }

        public string? CodeforcesHandle { get; set; }

        public string? GitHubHandle { get; set; }

        public string? LinkedInHandle { get; set; }

        public Group? Group { get; set; }

        public long? GroupId { get; set; }
    }
}

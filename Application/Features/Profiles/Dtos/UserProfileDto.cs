#nullable enable


namespace Application.Features.Profiles.Dtos
{
    public class UserProfileDto
    {
#nullable disable warnings
        public string FullName { get; set; }
        public string Email { get; set; }
        public string TelegramUsername { get; set; }
        public string? Country { get; set; }
        public string PhoneNumber { get; set; }
        public string? University { get; set; }
        public string? Department { get; set; }
        public int? GraduationYear { get; set; }
        public string? FavoriteLanguage { get; set; }
        public string? ShortBio { get; set; }
        public string? LeetCodeHandle { get; set; }
        public string? HackerrankHandle { get; set; }
        public string CodeforcesHandle { get; set; }
        public string? GitHubHandle { get; set; }
        public string? LinkedInHandle { get; set; }
        public string? ProfilePicture { get; set; }
        public string? Cv { get; set; }
#nullable restore warnings
    }
}

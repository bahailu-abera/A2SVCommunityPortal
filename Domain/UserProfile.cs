#nullable enable
namespace Domain;

public class UserProfile
{
    public long Id { get; set; }
    public string AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;

    public string FullName { get; set; } = null!;
    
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
    public string CodeforcesHandle { get; set; }
    public string? GitHubHandle { get; set; }
    public string? LinkedInHandle { get; set; }
    public Group? Group { get; set; }
    public long? GroupId { get; set; }
    public Waitlist? Waitlist { get; set; }
    public long WaitlistId { get; set; }
}
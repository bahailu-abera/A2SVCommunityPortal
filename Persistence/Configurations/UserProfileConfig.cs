using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class UserProfileConfig : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder
                .HasOne(p => p.Cv)
                .WithOne()
                .HasForeignKey<UserProfile>(p => p.CvUploadedFileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(p => p.ProfilePicture)
                .WithOne()
                .HasForeignKey<UserProfile>(p => p.AvatarUploadedFileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(u => u.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(u => u.GroupId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

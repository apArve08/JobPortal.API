using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.API.Data.Configurations;

public class JobSeekerProfileConfiguration : IEntityTypeConfiguration<JobSeekerProfile>
{
    public void Configure(EntityTypeBuilder<JobSeekerProfile> builder)
    {
        // One User → one JobSeekerProfile
        builder
            .HasOne(p => p.User)
            .WithOne(u => u.JobSeekerProfile)
            .HasForeignKey<JobSeekerProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Enforces one-profile-per-user at the DB level
        builder.HasIndex(p => p.UserId).IsUnique();

        builder.Property(p => p.Headline).HasMaxLength(200);
        builder.Property(p => p.Summary).HasMaxLength(3000);
        builder.Property(p => p.Location).HasMaxLength(200);
        builder.Property(p => p.Skills).HasMaxLength(1000);
        builder.Property(p => p.LinkedInUrl).HasMaxLength(500);
        builder.Property(p => p.GitHubUrl).HasMaxLength(500);
        builder.Property(p => p.PortfolioUrl).HasMaxLength(500);
        builder.Property(p => p.ResumeFileName).HasMaxLength(500);
    }
}

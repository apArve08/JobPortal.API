using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.API.Data.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs");

        builder.HasKey(j => j.Id);

        builder.Property(j => j.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(j => j.Description)
            .IsRequired()
            .HasColumnType("LONGTEXT"); // MySQL-specific: supports very long HTML/markdown descriptions

        builder.Property(j => j.Location)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(j => j.SalaryMin)
            .HasColumnType("decimal(18,2)");

        builder.Property(j => j.SalaryMax)
            .HasColumnType("decimal(18,2)");

        // Store enums as strings for readability in the DB
        builder.Property(j => j.JobType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(j => j.ExperienceLevel)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(j => j.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(j => j.Tags)
            .HasMaxLength(500);

        // ── Indexes for common search/filter queries ──────────────────────
        // Covering index on Status + CreatedAt speeds up "get active jobs sorted by newest"
        builder.HasIndex(j => new { j.Status, j.CreatedAt })
            .HasDatabaseName("IX_Jobs_Status_CreatedAt");

        builder.HasIndex(j => j.CompanyId)
            .HasDatabaseName("IX_Jobs_CompanyId");

        // ── Relationships ─────────────────────────────────────────────────
        // Job → Creator (Employer user)
        // Restrict so deleting a user does not silently wipe their job postings
        builder.HasOne(j => j.Creator)
            .WithMany()
            .HasForeignKey(j => j.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Job → Applications (cascade: removing a job removes its applications)
        builder.HasMany(j => j.Applications)
            .WithOne(a => a.Job)
            .HasForeignKey(a => a.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        // Job → SavedJobs
        builder.HasMany(j => j.SavedJobs)
            .WithOne(s => s.Job)
            .HasForeignKey(s => s.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        // Job → JobViews
        builder.HasMany(j => j.JobViews)
            .WithOne(v => v.Job)
            .HasForeignKey(v => v.JobId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

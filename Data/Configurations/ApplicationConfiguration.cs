using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.API.Data.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> builder)
    {
        builder.ToTable("Applications");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.ResumePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(a => a.CoverLetter)
            .HasColumnType("TEXT"); // Medium-length free text

        builder.Property(a => a.EmployerNote)
            .HasMaxLength(1000);

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        // ── Composite unique index ─────────────────────────────────────────
        // Prevents the same user applying to the same job twice.
        // This is a DATABASE-level constraint — the strongest guard.
        // Composite unique: prevents duplicate applications (JobId,UserId also covers JobId lookups)
        builder.HasIndex(a => new { a.JobId, a.UserId })
            .IsUnique()
            .HasDatabaseName("IX_Applications_JobId_UserId");

        // Separate index on UserId for "show me all MY applications" (JobSeeker dashboard)
        builder.HasIndex(a => a.UserId)
            .HasDatabaseName("IX_Applications_UserId");

        // ── Relationships ─────────────────────────────────────────────────
        builder.HasOne(a => a.User)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict); // Keep application records even if user deletes account
    }
}

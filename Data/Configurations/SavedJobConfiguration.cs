using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.API.Data.Configurations;

public class SavedJobConfiguration : IEntityTypeConfiguration<SavedJob>
{
    public void Configure(EntityTypeBuilder<SavedJob> builder)
    {
        builder.ToTable("SavedJobs");

        builder.HasKey(s => s.Id);

        // ── Composite unique index ─────────────────────────────────────────
        // A user cannot bookmark the same job twice
        builder.HasIndex(s => new { s.JobId, s.UserId })
            .IsUnique()
            .HasDatabaseName("IX_SavedJobs_JobId_UserId");

        // ── Relationships ─────────────────────────────────────────────────
        builder.HasOne(s => s.User)
            .WithMany(u => u.SavedJobs)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade); // Remove bookmarks when user deletes account
    }
}

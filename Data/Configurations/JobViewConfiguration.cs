using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.API.Data.Configurations;

public class JobViewConfiguration : IEntityTypeConfiguration<JobView>
{
    public void Configure(EntityTypeBuilder<JobView> builder)
    {
        builder.ToTable("JobViews");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.IpAddress)
            .HasMaxLength(45); // IPv6 max length is 45 characters

        builder.Property(v => v.UserAgent)
            .HasMaxLength(500);

        // ── Index ─────────────────────────────────────────────────────────
        // Statistics queries constantly filter by JobId + date range
        builder.HasIndex(v => new { v.JobId, v.ViewedAt })
            .HasDatabaseName("IX_JobViews_JobId_ViewedAt");

        // ── Relationships ─────────────────────────────────────────────────
        // UserId is nullable — guest views are allowed
        builder.HasOne(v => v.User)
            .WithMany(u => u.JobViews)
            .HasForeignKey(v => v.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull); // If user is deleted, keep view record but clear UserId
    }
}

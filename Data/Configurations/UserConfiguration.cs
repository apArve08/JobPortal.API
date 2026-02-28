using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortal.API.Data.Configurations;

/// <summary>
/// Fluent API configuration for the Users table.
/// We use IEntityTypeConfiguration to keep DbContext clean — one class per entity.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        // Unique index on Email — used for login lookup performance
        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(u => u.FullName)
            .IsRequired()
            .HasMaxLength(200);

        // Store enum as string ("Admin", "Employer", "JobSeeker") for
        // human-readable DB rows — easier to debug than integer 0/1/2
        builder.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(u => u.ProfilePictureUrl)
            .HasMaxLength(500);

        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        // One employer owns at most one company
        builder.HasOne(u => u.OwnedCompany)
            .WithOne(c => c.Owner)
            .HasForeignKey<Company>(c => c.OwnerId)
            .OnDelete(DeleteBehavior.Restrict); // Do not cascade-delete companies when user deleted
    }
}

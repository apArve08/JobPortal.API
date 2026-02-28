using JobPortal.API.Data.Configurations;
using JobPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Data;

/// <summary>
/// The single EF Core entry-point for the database.
/// We call ApplyConfigurationsFromAssembly so that every class implementing
/// IEntityTypeConfiguration in this project is automatically picked up —
/// no need to manually call modelBuilder.ApplyConfiguration(new XyzConfig()).
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // ── DbSets (one per entity = one per table) ───────────────────────────
    public DbSet<User> Users => Set<User>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
    public DbSet<JobView> JobViews => Set<JobView>();
    public DbSet<JobSeekerProfile> JobSeekerProfiles => Set<JobSeekerProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Scans the current assembly for all IEntityTypeConfiguration<T> classes
        // and applies them — this keeps OnModelCreating clean no matter how many
        // tables we add in the future.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    /// <summary>
    /// Automatically sets UpdatedAt before every save.
    /// This means services never need to set UpdatedAt manually.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Modified)
            {
                // Use reflection to set UpdatedAt on any entity that has the property
                var updatedAt = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");
                if (updatedAt != null)
                    updatedAt.CurrentValue = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

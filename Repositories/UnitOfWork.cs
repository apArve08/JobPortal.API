using JobPortal.API.Data;
using JobPortal.API.Models;
using JobPortal.API.Repositories.Interfaces;

namespace JobPortal.API.Repositories;

/// <summary>
/// Concrete UnitOfWork.  Each repository is created lazily (only when first
/// accessed) to avoid instantiating repositories that aren't needed.
/// The single ApplicationDbContext instance is shared across all repositories
/// so EF Core's change tracker works correctly within one request.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    // Backing fields — null until first accessed
    private IGenericRepository<User>? _users;
    private IGenericRepository<Company>? _companies;
    private IGenericRepository<Job>? _jobs;
    private IGenericRepository<Application>? _applications;
    private IGenericRepository<SavedJob>? _savedJobs;
    private IGenericRepository<JobView>? _jobViews;
    private IGenericRepository<JobSeekerProfile>? _jobSeekerProfiles;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<User> Users
        => _users ??= new GenericRepository<User>(_context);

    public IGenericRepository<Company> Companies
        => _companies ??= new GenericRepository<Company>(_context);

    public IGenericRepository<Job> Jobs
        => _jobs ??= new GenericRepository<Job>(_context);

    public IGenericRepository<Application> Applications
        => _applications ??= new GenericRepository<Application>(_context);

    public IGenericRepository<SavedJob> SavedJobs
        => _savedJobs ??= new GenericRepository<SavedJob>(_context);

    public IGenericRepository<JobView> JobViews
        => _jobViews ??= new GenericRepository<JobView>(_context);

    public IGenericRepository<JobSeekerProfile> JobSeekerProfiles
        => _jobSeekerProfiles ??= new GenericRepository<JobSeekerProfile>(_context);

    public async Task<int> SaveAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}

using JobPortal.API.Models;

namespace JobPortal.API.Repositories.Interfaces;

/// <summary>
/// Unit of Work coordinates multiple repositories under one transaction.
///
/// Why UnitOfWork?
///   Without it, each repository calls SaveChanges() independently.
///   If we add a Job AND update company stats, we want both to succeed or
///   both to roll back — that requires a single SaveChangesAsync() call.
///
/// Services call:
///   await _unitOfWork.Jobs.AddAsync(job);
///   _unitOfWork.Companies.Update(company);
///   await _unitOfWork.SaveAsync();   // ONE atomic commit
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<Company> Companies { get; }
    IGenericRepository<Job> Jobs { get; }
    IGenericRepository<Application> Applications { get; }
    IGenericRepository<SavedJob> SavedJobs { get; }
    IGenericRepository<JobView> JobViews { get; }
    IGenericRepository<JobSeekerProfile> JobSeekerProfiles { get; }

    Task<int> SaveAsync();
}

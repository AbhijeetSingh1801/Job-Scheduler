
using JobScheduler.Models;
using JobScheduler.DTOs;
using JobScheduler.Enums;
using JobScheduler.Data;
using Microsoft.EntityFrameworkCore;

namespace JobScheduler.Services;

public class JobStore
{
    private readonly JobDbContext _db;

    public JobStore(JobDbContext db)
    {
        _db = db;
    }

    public async Task<Job> AddAsync(CreateJobRequest request)
    {
        var newJob = new Job
        {
            Name = request.Name,
            Type = Enum.Parse<JobType>(request.Type, true),
            Payload = request.Payload,
            Priority = request.Priority,
            Status = JobStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.Jobs.Add(newJob);
        await _db.SaveChangesAsync();

        return newJob;
    }

    public async Task<List<Job>> GetAll()
    {
        return await _db.Jobs.ToListAsync();
    }

    public async Task<bool> UpdatePriorityAsync(int id, int priority)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == id);

        if (job == null || job.Status == JobStatus.Running)
            return false;

        job.Priority = priority;
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateStatusAsync(int id, JobStatus newStatus)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == id);

        if (job == null)
            return false;

        bool isValidTransition = job.Status switch
        {
            JobStatus.Pending =>
                newStatus == JobStatus.Running ||
                newStatus == JobStatus.Cancelled,

            JobStatus.Running =>
                newStatus == JobStatus.Completed ||
                newStatus == JobStatus.Failed,

            JobStatus.Failed =>
                newStatus == JobStatus.Pending,

            _ => false
        };

        if (!isValidTransition)
            return false;

        job.Status = newStatus;
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<List<Job>> GetFilteredJobsAsync(
        JobStatus? status,
        JobType? type,
        int page,
        int pageSize)
    {
        IQueryable<Job> query = _db.Jobs;

        if (status.HasValue)
            query = query.Where(j => j.Status == status.Value);

        if (type.HasValue)
            query = query.Where(j => j.Type == type.Value);

        return await query
            .OrderBy(j => j.Priority)
            .ThenBy(j => j.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }


    public async Task<Job?> GetNextPendingJobAsync()
    {
        var job =  await _db.Jobs
            .Where( j=> j.Status == JobStatus.Pending)
            .OrderByDescending( j => j.Priority)
            .ThenBy(j => j.Id)
            .FirstOrDefaultAsync();
        
        if (job == null)
            return null;
        
        job.Status = JobStatus.Running;
        await _db.SaveChangesAsync();
        return job;
    }
}

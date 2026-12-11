using JobScheduler.Models;
using JobScheduler.DTOs;
using JobScheduler.Enums;
namespace JobScheduler.Services;
using JobScheduler.Data;

public class JobStore
{
    private readonly JobDbContext _db;

    public JobStore(JobDbContext db)
    {
        _db = db;
    }

    public Job Add(CreateJobRequest request)
    {
        var newJob = new Job
        {
            Id = _nextId++,
            Name = request.Name,
            Type = Enum.Parse<JobType>(request.Type, true),
            Payload = request.Payload,
            Priority = request.Priority,
            Status = JobStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _jobs.Add(newJob);

        return newJob;
    }

     public List<Job> GetAll()
    {
        return _jobs;
    }


    public bool UpdatePriority(int id, int priority)
    {
        // Find the job
        var job = _jobs.FirstOrDefault(j => j.Id == id);

        // Check whether job exists
        if (job == null)
        {
            return false;
        }

        // Don't change priority if job is running
        if (job.Status == JobStatus.Running)
        {
            return false;
        }

        // Update priority
        job.Priority = priority;

        return true;
    }


    public bool UpdateStatus(int id, JobStatus newStatus)
    {
        var job = _jobs.FirstOrDefault(j => j.Id == id);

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

        return true;
   }

    public List<Job> GetFilteredJobs(
        JobStatus? status,
        JobType? type,
        int page,
        int pageSize)
    {
        var query = _jobs.AsQueryable();

        if (status.HasValue)
            query = query.Where(j => j.Status == status.Value);

        if (type.HasValue)
            query = query.Where(j => j.Type == type.Value);

        query = query.OrderBy(j => j.Priority);

        return query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
}
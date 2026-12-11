using JobScheduler.Models;
using JobScheduler.DTOs;
using JobScheduler.Enums;
namespace JobScheduler.Services;


public class JobStore
{
    private readonly List<Job> _jobs = new();
    private int _nextId = 1;

    public Job Add(CreateJobRequest request)
    {
        var newJob = new Job
        {
            Id = _nextId++,
            Name = request.Name,
            Type = Enum.Parse<JobType>(request.Type, true),
            Payload = request.Payload,
            Priority = request.Priority,
            Status = "Pending",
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
        if (job.Status == "Running")
        {
            return false;
        }

        // Update priority
        job.Priority = priority;

        return true;
    }
}
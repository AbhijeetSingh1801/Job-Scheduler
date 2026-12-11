namespace JobScheduler.Enums;

public enum JobType
{
    Email, 
    Report,
    Webhook,
    Cleanup
}

public enum JobStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Cancelled
}
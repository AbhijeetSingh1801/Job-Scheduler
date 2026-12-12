using JobScheduler.Enums;
namespace JobScheduler.Models;

public class JobSchedule
{
    public int Id {get; set;}
    public string Name {get; set;} = "";
    public JobType Type {get; set;}
    public string Payload {get; set;} = "";
    public int Priority {get; set;}
    public string CronExpression {get; set;}
    public string TimeZone {get; set;} = "Asia/Kolkata";
    public bool IsActive {get; set;} = true;
    public DateTime? NextRunAt {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
}
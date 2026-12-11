using System.Text.Json;
using JobScheduler.Enums;

namespace JobScheduler.Models;

public class Job
{
    public int Id {get; set;}
    public string Name{get; set;}
    public JobType Type {get; set;}
    public JsonElement Payload {get; set;} 
    public string Status {get; set;} = "Pending";
    public int Priority { get; set; } = 3;
    public int RetryCount { get; set; }
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt {get; set;}
}

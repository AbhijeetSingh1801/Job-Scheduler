
using System.ComponentModel.DataAnnotations;

namespace JobScheduler.DTOs;

public class CreateScheduleRequest
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = "";

    [Required]
    public string Type { get; set; } = "";

    [Required]
    public string Payload { get; set; } = "";

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    [Required]
    public string CronExpression { get; set; } = "";

    public string TimeZone { get; set; } = "Asia/Kolkata";
}

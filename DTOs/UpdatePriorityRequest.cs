using System.ComponentModel.DataAnnotations;

namespace JobScheduler.DTOs;

public class UpdatePriorityRequest
{
    [Range(1, 5)]
    public int Priority { get; set; }
}
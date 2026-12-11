using System.ComponentModel.DataAnnotations;

namespace JobScheduler.DTOs;

public class UpdateStatusRequest
{
    [Required]
    public string Status { get; set; }
}
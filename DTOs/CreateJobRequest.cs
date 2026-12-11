using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using JobScheduler.Enums;

namespace JobScheduler.DTOs;

public class CreateJobRequest
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = "";

    [Required]
    public string Type { get; set; } = "";

    [Required]
    public JsonElement Payload { get; set; } 

    [Range(1, 5)]
    public int Priority { get; set; }
}
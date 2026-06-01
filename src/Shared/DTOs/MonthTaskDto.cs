using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class MonthTaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Order { get; set; }
}

public class CreateMonthTaskRequest
{
    [Required, MaxLength(500)]
    public string Title { get; set; } = string.Empty;
}

public class UpdateMonthTaskRequest
{
    public bool? IsCompleted { get; set; }
    public string? Title { get; set; }
    public int? Order { get; set; }
}

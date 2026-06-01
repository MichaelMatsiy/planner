using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class ImportantDateDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public bool IsCompleted { get; set; }
}

public class CreateImportantDateRequest
{
    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    public DateOnly Date { get; set; }
}

public class UpdateImportantDateRequest
{
    public bool? IsCompleted { get; set; }
    public string? Title { get; set; }
    public DateOnly? Date { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Planner.Shared.DTOs;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Outcome";
    public string Color { get; set; } = "#607D8B";
    public bool IsDefault { get; set; }
}

public class CreateCategoryRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = "Outcome";

    public string Color { get; set; } = "#607D8B";
}

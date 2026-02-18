using System.ComponentModel.DataAnnotations;

namespace StudyGroupTracker.Models;

public class AssignmentItem
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [StringLength(300)]
    public string? Notes { get; set; }

    [Required]
    public DateTime DueDate { get; set; } = DateTime.Today;

    // Simple categorization
    [Required]
    public string Status { get; set; } = "To Do"; // To Do, In Progress, Done

    // Optional Priority tag
    [Required]
    public string Priority { get; set; } = "Medium"; // High, Medium, Low

    // relacionamento com curso
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    // vínculo com usuário logado
    public string OwnerUserId { get; set; } = "";
}

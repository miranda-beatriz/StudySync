using System.ComponentModel.DataAnnotations;

namespace StudyGroupTracker.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Title { get; set; } = "";

    [StringLength(300)]
    public string? Notes { get; set; }

    [Required]
    public string Status { get; set; } = "Todo"; // Todo, Doing, Done

    public DateTime? DueDate { get; set; }

    // opcional: vínculo com usuário
    public string? OwnerUserId { get; set; }
}

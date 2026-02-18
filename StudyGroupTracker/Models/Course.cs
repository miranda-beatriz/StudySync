using System.ComponentModel.DataAnnotations;

namespace StudyGroupTracker.Models;

public class Course
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Code { get; set; } = ""; // ex: "CSE 310"

    [Required, StringLength(80)]
    public string Name { get; set; } = ""; // ex: "Data Structures"

    // vínculo com usuário logado
    public string OwnerUserId { get; set; } = "";

    public List<AssignmentItem> Assignments { get; set; } = new();
}

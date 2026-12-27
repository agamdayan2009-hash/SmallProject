using SQLite;

namespace SmallProject.Models;

[Table("HelpRequests")]
public class HelpRequest
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Category { get; set; } = "אוכל חם";
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }

    public int CreatorUserId { get; set; }
    public string CreatorName { get; set; } = string.Empty;

    public int? AssignedVolunteerId { get; set; }
    public string? AssignedVolunteerName { get; set; }

    // פתוח | בטיפול | הושלם
    public string Status { get; set; } = "פתוח";
}
//
using SQLite;

namespace SmallProject.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    [Unique]
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    // Volunteer | Recipient | Organization | Admin
    public string Role { get; set; } = "Volunteer";

    public bool IsLocked { get; set; } = false;
}
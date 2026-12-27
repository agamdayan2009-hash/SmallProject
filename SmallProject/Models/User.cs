using SQLite;

namespace SmallProject.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool IsLocked { get; set; }
}
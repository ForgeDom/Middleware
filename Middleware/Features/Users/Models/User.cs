namespace Middleware.Features.Users.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // FK на Статус
    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    // FK на Роль
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}

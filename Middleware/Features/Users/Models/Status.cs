namespace Middleware.Features.Users.Models;

public class Status
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    // Зворотна навігація
    public ICollection<User> Users { get; set; } = new List<User>();
}

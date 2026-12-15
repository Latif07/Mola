using Microsoft.AspNetCore.Identity;

namespace Mola.Api.Models;

// Ebeveyn = kimlik kullanıcısı (ASP.NET Core Identity). Bir AppUser = bir "aile".
public class AppUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Child> Children { get; set; } = new List<Child>();
}

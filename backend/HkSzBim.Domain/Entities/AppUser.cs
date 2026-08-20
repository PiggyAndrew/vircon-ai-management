using Microsoft.AspNetCore.Identity;

namespace HkSzBim.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    public int? TeamId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
}

using Microsoft.AspNetCore.Identity;

namespace Takid.Core.Entities.Identity;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public int? GuardId { get; set; }  // linked guard (for Guard role)
}

using Microsoft.AspNetCore.Identity;

namespace VaultGuard.IdentityServer.Entities;

public class User:IdentityUser<Guid>
{
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
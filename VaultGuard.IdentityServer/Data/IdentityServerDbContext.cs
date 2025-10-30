using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VaultGuard.IdentityServer.Entities;

namespace VaultGuard.IdentityServer.Data;

public class IdentityServerDbContext:IdentityDbContext<User,Role, Guid>
{
    public IdentityServerDbContext(DbContextOptions<IdentityServerDbContext> options) : base(options)
    {
        
    }
    
    
}
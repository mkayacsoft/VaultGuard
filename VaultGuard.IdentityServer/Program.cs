using Duende.IdentityServer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VaultGuard.IdentityServer.Data;
using VaultGuard.IdentityServer.Entities;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

//DbContext
builder.Services.AddDbContext<IdentityServerDbContext>(options =>
{
options.UseNpgsql(config.GetConnectionString("DefaultConnection"));
});

//Identity
builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<IdentityServerDbContext>()
    .AddDefaultTokenProviders();

//IdentityServer
builder.Services.AddIdentityServer(options =>
{
    options.EmitStaticAudienceClaim = true;
})
.AddInMemoryApiScopes( new List<ApiScope>
{
    new ("vault.read","Read access to vault"),
    new ("vault.write","Write access to vault")
})
.AddInMemoryClients(new List<Client>
{
    new()
    {
        ClientId = "vaultuard-api",
        ClientName = "Vault Guard Main API",
        AllowedGrantTypes = GrantTypes.ClientCredentials,
        ClientSecrets = { new Secret("super-secret-key".Sha256()) },
        AllowedScopes = { "vault.read", "vault.write" }
    }
})
.AddAspNetIdentity<User>()
.AddDeveloperSigningCredential();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseIdentityServer();
app.UseAuthorization();

app.MapControllers();

app.Run();

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KhubisWebApp.Data;

/// <summary>
/// EF Core database context for ASP.NET Core Identity.
/// Uses SQLite in development; configurable for Azure SQL in production.
/// </summary>
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}

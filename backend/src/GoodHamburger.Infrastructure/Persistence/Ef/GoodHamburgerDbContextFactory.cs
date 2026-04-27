using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GoodHamburger.Infrastructure.Persistence.Ef;

public sealed class GoodHamburgerDbContextFactory : IDesignTimeDbContextFactory<GoodHamburgerDbContext>
{
    public GoodHamburgerDbContext CreateDbContext(string[] args)
    {
        // Prefer env var; fallback to a sensible local default.
        var cs =
            Environment.GetEnvironmentVariable("GOODHAMBURGER_SQLSERVER") ??
            "Server=localhost;Database=GoodHamburger;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<GoodHamburgerDbContext>()
            .UseSqlServer(cs)
            .Options;

        return new GoodHamburgerDbContext(options);
    }
}


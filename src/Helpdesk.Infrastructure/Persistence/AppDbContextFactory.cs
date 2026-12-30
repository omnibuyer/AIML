using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Helpdesk.Infrastructure.Persistence;

/// <summary>
/// Used only by the <c>dotnet ef</c> tools. Reads the connection string from HELPDESK_DB.
/// Set HELPDESK_SEED=true to add sample tickets on <c>database update</c>.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("HELPDESK_DB");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "Set the HELPDESK_DB environment variable to a PostgreSQL connection string.");

        var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connectionString);

        if (Environment.GetEnvironmentVariable("HELPDESK_SEED") == "true")
            options.UseSeeding((db, _) => SampleTickets.Seed(db));

        return new AppDbContext(options.Options);
    }
}

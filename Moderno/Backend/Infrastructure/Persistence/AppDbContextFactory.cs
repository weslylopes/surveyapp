using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Moderno.Backend.Domain.Persistence;
using Moderno.Backend.Infrastructure.Services;

namespace Moderno.Backend.Infrastructure.Persistence;

/// <summary>
/// Factory usada pelo EF Core CLI (dotnet ef migrations) para instanciar o DbContext
/// sem um IHttpContextAccessor disponível. Injeta o NullTenantContext que desabilita
/// os Global Query Filters e permite que as migrations enxerguem o schema completo.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // Connection string usada apenas em tempo de design (migrations).
        // Em produção, a connection string vem do appsettings.json via AddInfrastructure().
        var connectionString = Environment.GetEnvironmentVariable("MIGRATION_CONNECTION_STRING")
            ?? "Server=(localdb)\\mssqllocaldb;Database=SurveyApp;Trusted_Connection=True;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString,
            sql => sql.MigrationsAssembly(typeof(AppDbContextFactory).Assembly.FullName));

        return new AppDbContext(optionsBuilder.Options, new NullTenantContext());
    }
}

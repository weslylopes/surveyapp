using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moderno.Backend.Domain.Interfaces;
using Moderno.Backend.Domain.Persistence;
using Moderno.Backend.Infrastructure.Services;

namespace Moderno.Backend.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DefaultConnection is not configured.");
        }

        // IHttpContextAccessor necessário para TenantContext resolver as claims do JWT por request
        services.AddHttpContextAccessor();

        // TenantContext é Scoped: um por request, garante isolamento de dados por sessão HTTP
        services.AddScoped<ITenantContext, TenantContext>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(ServiceCollectionExtensions).Assembly.FullName)));

        return services;
    }
}


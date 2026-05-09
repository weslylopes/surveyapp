using Microsoft.Extensions.DependencyInjection;
using Moderno.Backend.Application.Services;
using Moderno.Backend.Application.Services.Interfaces;

namespace Moderno.Backend.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthApplicationService, AuthApplicationService>();
        services.AddScoped<IManagementApplicationService, ManagementApplicationService>();
        services.AddScoped<ISurveyApplicationService, SurveyApplicationService>();
        services.AddScoped<IAnalyticsApplicationService, AnalyticsApplicationService>();
        services.AddScoped<IPesquisaApplicationService, PesquisaApplicationService>();
        return services;
    }
}

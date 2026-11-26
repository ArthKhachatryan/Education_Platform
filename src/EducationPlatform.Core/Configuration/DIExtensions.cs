using EducationPlatform.Core.EndpointsSettings;
using EducationPlatform.Core.Features.Lessons;
using Serilog;
using Serilog.Exceptions;

namespace EducationPlatform.Core.Configuration;

public static class DIExtensions
{
    public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<CreateHandler>();
        return services
            .AddSerilogLogging(configuration)
            .AddOpenApiSpec()
            .AddEndpoints();
    }

    private static IServiceCollection AddOpenApiSpec(this IServiceCollection services)
    {
        services.AddOpenApi();
        return services;
    }

    private static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        services.AddEndpoints(typeof(Program).Assembly);
        return services;
    }

    private static IServiceCollection AddSerilogLogging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSerilog((sp, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(sp)
            .Enrich.FromLogContext()
            .Enrich.WithExceptionDetails()
            .Enrich.WithProperty("ServiceName", "LessonService"));
        return services;
    }
}

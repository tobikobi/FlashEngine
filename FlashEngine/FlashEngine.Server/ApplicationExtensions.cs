using FlashEngine.Infrastructure.Data;

namespace FlashEngine.Server;

public static class ApplicationExtensions
{
    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.AddServiceDefaults();
        builder.AddRedisClientBuilder("cache")
            .WithOutputCache();

        builder.AddNpgsqlDbContext<AddDbContext>("flashsaledb");

        builder.Services.AddProblemDetails();
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();

        return builder;
    }

    public static WebApplication ConfigureApplication(this WebApplication app)
    {
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapControllers();


        app.UseOutputCache();
        app.MapDefaultEndpoints();
        app.UseFileServer();

        return app;
    }
}
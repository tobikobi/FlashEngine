using FlashEngine.Domain.Interface;
using FlashEngine.Domain.Repository;
using FlashEngine.DomainService.Interface;
using FlashEngine.DomainService.Service;
using FlashEngine.Infrastructure.Auth;
using FlashEngine.Infrastructure.Cache;
using FlashEngine.Infrastructure.Data;
using FlashEngine.Infrastructure.Data.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FlashEngine.Server;

public static class ApplicationExtensions
{
    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.AddServiceDefaults();
        builder.AddRedisClientBuilder("cache")
            .WithOutputCache();

        builder.AddNpgsqlDbContext<AppDbContext>("flashsaledb",
            configureDbContextOptions: options => options.UseSnakeCaseNamingConvention());

        builder.Services.AddProblemDetails();
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();

        //DI registrations
        //Services
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IPaymentService, PaymentService>();
        builder.Services.AddScoped<IProductService, ProductService>();
        builder.Services.AddScoped<IOutboxMessageService, OutboxMessageService>();
        //Repositories
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();
        //Cache
        builder.Services.AddSingleton<IInventoryCache, RedisInventoryCache>();
        //Auth
        builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();


        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
                };
            });

        builder.Services.AddAuthorization();

        return builder;
    }

    public static WebApplication ConfigureApplication(this WebApplication app)
    {
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();


        app.UseOutputCache();
        app.MapDefaultEndpoints();
        app.UseFileServer();

        return app;
    }
}
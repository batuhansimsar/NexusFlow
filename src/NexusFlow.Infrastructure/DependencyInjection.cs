using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using NexusFlow.Application.Common.Interfaces;
using NexusFlow.Domain.Interfaces;
using NexusFlow.Infrastructure.Authorization.Handlers;
using NexusFlow.Infrastructure.Hubs;
using NexusFlow.Infrastructure.Persistence;
using NexusFlow.Infrastructure.Services;
using StackExchange.Redis;

namespace NexusFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
        
        // Register IApplicationDbContext
        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // SignalR with Redis backplane
        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConnection))
        {
            services.AddSignalR()
                .AddStackExchangeRedis(redisConnection, options =>
                {
                    options.Configuration.ChannelPrefix = RedisChannel.Literal("NexusFlow");
                });
        }
        else
        {
            services.AddSignalR(); // Without Redis for local development
        }

        // Authentication - JWT
        var jwtSecret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
        var key = Encoding.UTF8.GetBytes(jwtSecret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false; // Set to true in production
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            // Support JWT in SignalR
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                    {
                        context.Token = accessToken;
                    }
                    
                    return Task.CompletedTask;
                }
            };
        });
        // Authorization - Policies and Handlers
        services.AddAuthorizationCore(options =>
        {
            // Role-based policies
            options.AddPolicy("RequireUserRole", policy => 
                policy.RequireRole("User", "Moderator", "Admin"));
            
            options.AddPolicy("RequireModeratorRole", policy => 
                policy.RequireRole("Moderator", "Admin"));
            
            options.AddPolicy("RequireAdminRole", policy => 
                policy.RequireRole("Admin"));
        });

        // Register custom authorization handlers
        services.AddScoped<IAuthorizationHandler, RoomMemberHandler>();
        services.AddScoped<IAuthorizationHandler, RoomPermissionHandler>();

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddSingleton<IFileStorageService, MinioFileStorageService>();

        return services;
    }
}

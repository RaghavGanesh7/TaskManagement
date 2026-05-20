using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Application.Tasks.Interfaces;
using TaskManagement.Infrastructure.Auth;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Database connection string is required.");
        }

        services.AddDbContext<TaskManagementDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ITaskItemRepository, TaskItemRepository>();
        services.AddScoped<IUserRepository,     UserRepository>();
        services.AddScoped<IPasswordHasher,     PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator,  JwtTokenGenerator>();

        return services;
    }
}
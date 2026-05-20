namespace TaskManagement.Application;

using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Auth.Interfaces;
using TaskManagement.Application.Auth.Services;
using TaskManagement.Application.Tasks.Interfaces;
using TaskManagement.Application.Tasks.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITaskItemService, TaskItemService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}

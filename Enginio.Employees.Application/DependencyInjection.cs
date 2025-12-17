namespace Enginio.Employees.Application;

using Enginio.Employees.Application.Interfaces;
using Enginio.Employees.Application.Services;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<IEmployeeService, EmployeeService>();

        return services;
    }
}

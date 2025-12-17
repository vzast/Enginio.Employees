using Enginio.Employees.Application.Interfaces;
using Enginio.Employees.Presistance.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.Data;

namespace Enginio.Employees.Presistance;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistance(this IServiceCollection services, string connection)
    {
        services.AddScoped<IDbConnection>(sp => new SqlConnection(connection));

        services.AddTransient<IEmployeeRepository, EmployeeRepository>();
        return services;
    }
}

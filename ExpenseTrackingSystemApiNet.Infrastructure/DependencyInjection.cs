using ExpenseTrackingSystemApiNet.Application.Interfaces;
using ExpenseTrackingSystemApiNet.Application.Profiles;
using ExpenseTrackingSystemApiNet.Application.Services;
using ExpenseTrackingSystemApiNet.Domain.Enums;
using ExpenseTrackingSystemApiNet.Domain.Interfaces;
using ExpenseTrackingSystemApiNet.Infrastructure.Auth;
using ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo;
using ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Mongo.Repositories;
using ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational;
using ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational.Repositories;
using ExpenseTrackingSystemApiNet.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTrackingSystemApiNet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration.GetSection("DatabaseProvider").Value ?? "SqlServer";

        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IEmailService, EmailService>();

        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IExportService, ExportService>();

        services.AddAutoMapper(typeof(MappingProfile));

        if (provider.Equals("MongoDB", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<MongoDbContext>();
            services.AddScoped<IUnitOfWork, MongoUnitOfWork>();
            services.AddScoped<IExpenseRepository, MongoExpenseRepository>();
            services.AddScoped<ICategoryRepository, MongoCategoryRepository>();
            services.AddScoped<IBudgetRepository, MongoBudgetRepository>();
            services.AddScoped<IUserRepository, MongoUserRepository>();
            services.AddScoped<IAuditLogRepository, MongoAuditLogRepository>();
        }
        else
        {
            var connectionString = configuration.GetConnectionString(provider) ?? configuration.GetConnectionString("DefaultConnection");

            switch (provider.ToLower())
            {
                case "mysql":
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
                    break;
                case "postgresql":
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseNpgsql(connectionString));
                    break;
                case "sqlite":
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlite(connectionString));
                    break;
                default:
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlServer(connectionString));
                    break;
            }

            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IBudgetRepository, BudgetRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        }

        return services;
    }
}

using Core.Hosting.Implementation;
using Asp.Versioning;
using Core.Data.Interfaces;
using Core.Security.Interfaces;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.Providers;
using SLK.DataAccess.Repositories.Contracts;
using SLK.DataAccess.Repositories.Providers;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto.Implementation;
using SLK.Dto.Interfaces;
using SLK.BServices.Contracts;
using SLK.BServices.Providers;
using SLK.Services.Operations.Contracts;
using SLK.Services.Operations.Providers;
using Core.Hosting.Interfaces;

public class Program
{
    public static void Main(string[] args)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        bool debuger = false;
#if DEBUG
        debuger = true;
#endif
        var options = new BuilderOptions
        {
            EnableCors = true,
            CorsPolicyName = "AllowFrontend",
            ConfigureCors = policy =>
            {
                policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000", "http://localhost:5173", "http://127.0.0.1:5173")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            }
        };

        HostEngine.Run("SLK.Applications.User", debuger, registredServices, initApp, options);
    }
    static void registredServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        RegisterCoreLibraryService<IConnectionStringProvider>(services, "ConnectionStringProvider");
        RegisterCoreLibraryService<IAuthService>(services, "AuthService");
        RegisterCoreLibraryService<ICommonMapper>(services, "CommonMapper");

        services.AddApiVersioning(opt =>
        {
            opt.DefaultApiVersion = new ApiVersion(1, 0);
            opt.ApiVersionReader = new UrlSegmentApiVersionReader();
            opt.ReportApiVersions = true;
        });

        services.AddScoped<IUserCommandRepository, UserCommandRepository>();
        services.AddScoped<IUserWriteOperations, UserWriteOperations>();

        services.AddScoped<IRoleCommandRepository, RoleCommandRepository>();
        services.AddScoped<IRoleWriteOperations, RoleWriteOperations>();

        services.AddScoped<IRoleQueryRepository, RoleQueryRepository>();
        services.AddScoped<IRoleReadOperations, RoleReadOperations>();

        services.AddScoped<IBranchCommandRepository, BranchCommandRepository>();
        services.AddScoped<IBranchWriteOperations, BranchWriteOperations>();

        services.AddScoped<IBranchQueryRepository, BranchQueryRepository>();
        services.AddScoped<IBranchReadOperations, BranchReadOperations>();

        services.AddScoped<IPermissionsCommandRepository, PermissionsCommandRepository>();
        services.AddScoped<IPermissionsWriteOperations, PermissionsWriteOperations>();

        services.AddScoped<IPermissionsQueryRepository, PermissionsQueryRepository>();
        services.AddScoped<IPermissionsReadOperations, PermissionsReadOperations>();

        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IAuthOperations, AuthOperations>();

        services.AddScoped<IUserQueryRepository, UserQueryRepository>();
        services.AddScoped<IUserReadOperations, UserReadOperations>();

        services.AddScoped<ISystemConfigCommandRepository, SystemConfigCommandRepository>();
        services.AddScoped<ISystemConfigWriteOperations, SystemConfigWriteOperations>();

        services.AddScoped<ISystemConfigQueryRepository, SystemConfigQueryRepository>();
        services.AddScoped<ISystemConfigReadOperations, SystemConfigReadOperations>();

        services.AddScoped<ICommonQueryRepository, CommonQueryRepository>();
        services.AddScoped<ICommonReadOperations, CommonReadOperations>();

        services.AddScoped<ICommonCommandRepository, CommonCommandRepository>();
        services.AddScoped<ICommonWriteOperations, CommonWriteOperations>();

        services.AddSingleton<IEntityMapper, EntityMapper>();
        services.AddSingleton<IDtoMappers, DtoMappers>();

        services.Configure<Swashbuckle.AspNetCore.SwaggerUI.SwaggerUIOptions>(options =>
        {
            options.DefaultModelsExpandDepth(-1);
        });
    }

    static void initApp()
    {
        ServiceFactory.UseServiceScoped<ILogger<Program>>(logger =>
        {
            logger.Log(LogLevel.Information, "Service logger");
        });
    }

    static void RegisterCoreLibraryService<TService>(IServiceCollection services, string preferredTypeName)
        where TService : class
    {
        var assembly = typeof(TService).Assembly;
        var implementationType = assembly
            .GetTypes()
            .FirstOrDefault(type =>
                type.IsClass
                && !type.IsAbstract
                && typeof(TService).IsAssignableFrom(type)
                && string.Equals(type.Name, preferredTypeName, StringComparison.Ordinal))
            ?? assembly
                .GetTypes()
                .FirstOrDefault(type =>
                    type.IsClass
                    && !type.IsAbstract
                    && typeof(TService).IsAssignableFrom(type));

        if (implementationType == null)
        {
            throw new InvalidOperationException(
                $"Unable to locate a Core.Libraries implementation for {typeof(TService).FullName}.");
        }

        services.AddScoped(typeof(TService), implementationType);
    }
}

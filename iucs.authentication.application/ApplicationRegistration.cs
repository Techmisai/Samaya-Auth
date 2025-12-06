using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace iucs.authentication.application
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IApplicationService, ApplicationService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IModulePermissionService, ModulePermissionService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IRoleModuleService, RoleModuleService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<IUserMenuPermissionService, UserMenuPermissionService>();
            services.AddScoped<IRoleMenuPermissionService, RoleMenuPermissionService>();
            services.AddScoped<IRolePermissionsService, RolePermissionsService>();
            services.AddScoped<IConfigrationService, ConfigrationService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}

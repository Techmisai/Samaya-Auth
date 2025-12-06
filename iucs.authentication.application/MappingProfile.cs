using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.Configration;
using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.Module;
using iucs.authentication.application.Dto.ModulePermission;
using iucs.authentication.application.Dto.Permission;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Dto.RoleMenuPermission;
using iucs.authentication.application.Dto.RoleModulePermission;
using iucs.authentication.application.Dto.RolePermission;
using iucs.authentication.application.Dto.User;
using iucs.authentication.application.Dto.UserMenuPermission;
using iucs.authentication.application.Dto.UserPermission;
using iucs.authentication.domain.Entity.Masters;

namespace iucs.authentication.application
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //User
            CreateMap<User, LoginDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, CreateUserDto>().ReverseMap();
            CreateMap<User, UpdateUserDto>().ReverseMap();

            //Role
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<Role, CreateRoleDto>().ReverseMap();
            CreateMap<Role, UpdateRoleDto>().ReverseMap();

            //UserPermission
            CreateMap<UserPermission, UserPermissionDto>().ReverseMap();
            CreateMap<UserPermission, CreateUserPermissionDto>().ReverseMap();
            CreateMap<UserPermission, UpdateUserPermissionDto>().ReverseMap();

            //Application
            CreateMap<Application, ApplicationDto>().ReverseMap();
            CreateMap<Application, CreateApplicationDto>().ReverseMap();
            CreateMap<Application, UpdateApplicationDto>().ReverseMap();
            
            //Module
            CreateMap<Module, ModuleDto>().ReverseMap();
            CreateMap<Module, CreateModuleDto>().ReverseMap();
            CreateMap<Module, UpdateModuleDto>().ReverseMap();
            
            //ModulePermission
            CreateMap<UserModulePermission, ModulePermissionDto>().ReverseMap();
            CreateMap<UserModulePermission, CreateModulePermissionDto>().ReverseMap();
            CreateMap<UserModulePermission, UpdateModulePermissionDto>().ReverseMap();
            
            //Permission
            CreateMap<Permission, PermissionDto>().ReverseMap();
            CreateMap<Permission, CreatePermissionDto>().ReverseMap();
            CreateMap<Permission, UpdatePermissionDto>().ReverseMap();

            //RoleModule
            CreateMap<RoleModulePermission, RoleModuleDto>().ReverseMap();
            CreateMap<RoleModulePermission, CreateRoleModuleDto>().ReverseMap();
            CreateMap<RoleModulePermission, UpdateRoleModuleDto>().ReverseMap();

            //Menu
            CreateMap<Menu, MenuDto>().ReverseMap();
            CreateMap<Menu, CreateMenuDto>().ReverseMap();
            CreateMap<Menu, UpdateMenuDto>().ReverseMap();

            //UserMenuPermission
            CreateMap<UserMenuPermission, UserMenuPermissionDto>().ReverseMap();
            CreateMap<UserMenuPermission, CreateUserMenuPermissionDto>().ReverseMap();
            CreateMap<UserMenuPermission, UpdateUserMenuPermissionDto>().ReverseMap();

            //RoleMenuPermission
            CreateMap<RoleMenuPermission, RoleMenuPermissionDto>().ReverseMap();
            CreateMap<RoleMenuPermission, CreateRoleMenuPermissionDto>().ReverseMap();
            CreateMap<RoleMenuPermission, UpdateRoleMenuPermissionDto>().ReverseMap();

            //RolePermission
            CreateMap<RolePermission, RolePermissionDto>().ReverseMap();
            CreateMap<RolePermission, CreateRolePermissionDto>().ReverseMap();
            CreateMap<RolePermission, UpdateRolePermissionDto>().ReverseMap();

            //Configration
            CreateMap<Configration, ConfigrationDto>().ReverseMap();
            CreateMap<Configration, CreateConfigrationDto>().ReverseMap();
            CreateMap<Configration, UpdateConfigrationDto>().ReverseMap();
        }
    }
}

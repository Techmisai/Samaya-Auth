using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.RoleMenuPermission;
using iucs.authentication.application.Dto.RoleModulePermission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using NuGet.Protocol.Core.Types;

namespace iucs.authentication.application.Service
{
    public interface IRoleMenuPermissionService
    {
        Task<RoleMenuPermissionDto> CreateAsync(CreateRoleMenuPermissionDto dto, string clientId);
        Task<IEnumerable<RoleMenuPermissionDto>> GetAllAsync();
        Task<RoleMenuPermissionDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateRoleMenuPermissionDto updateUsersDTO, string clientId);
        Task DeleteAsync(int id);
        Task<List<string>> GetSidebarMenusByUserIdAsync(string empCode);
        Task<bool> DeleteByRoleIdAsync(int roleId);
    }
    public class RoleMenuPermissionService : IRoleMenuPermissionService
    {
        private readonly IRoleMenuRepository _roleMenuRepository;
        private readonly IAuthRepository _authRepository;
        private readonly IMapper _mapper;
        private readonly IServiceScopeFactory _scopeFactory;

        public RoleMenuPermissionService(IMapper mapper, IRoleMenuRepository roleMenuRepository, IAuthRepository authRepository,
                IServiceScopeFactory scopeFactory)
        {
            _roleMenuRepository = roleMenuRepository;
            _mapper = mapper;
            _authRepository = authRepository;
            _scopeFactory = scopeFactory;
        }

        //public async Task<RoleMenuPermissionDto> CreateAsync(CreateRoleMenuPermissionDto createRoleMenuPermissionDto)
        //{
        //    var roleMenu = _mapper.Map<RoleMenuPermission>(createRoleMenuPermissionDto);

        //    try
        //    {
        //        var roleMenuEntity = await _roleMenuRepository.CreateAsync(roleMenu);
        //        var entity = _mapper.Map<RoleMenuPermissionDto>(roleMenuEntity);

        //        return entity;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Failed to create module");
        //    }
        //}

        public async Task<RoleMenuPermissionDto> CreateAsync(CreateRoleMenuPermissionDto dto, string clientId)
        {
            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IRoleMenuRepository>();

            var entity = new RoleMenuPermission
            {
                RoleId = dto.RoleId,
                MenuId = dto.MenuId,
                PermissionId = dto.PermissionId,
                ClientId = int.Parse(clientId)
            };

            var saved = await repository.AddAsync(entity);

            return new RoleMenuPermissionDto
            {
                RoleMenuPermissionId = saved.RoleMenuPermissionId,
                RoleId = saved.RoleId,
                MenuId = saved.MenuId,
                PermissionId = saved.PermissionId
            };
        }
        public async Task DeleteAsync(int id)
        {
            var roleMenu = await _roleMenuRepository.GetByIdAsync(x => x.RoleMenuPermissionId == id);
            await _roleMenuRepository.DeleteAsync(roleMenu);
        }
        public async Task<IEnumerable<RoleMenuPermissionDto>> GetAllAsync()
        {
            var roleMenu = await _roleMenuRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<RoleMenuPermissionDto>>(roleMenu);
        }
        public async Task<RoleMenuPermissionDto> GetByIdAsync(int id)
        {
            var roleMenu = await _roleMenuRepository.GetByIdAsync(x => x.RoleMenuPermissionId == id);
            return _mapper.Map<RoleMenuPermissionDto>(roleMenu);
        }
        public async Task UpdateAsync(UpdateRoleMenuPermissionDto updateRoleMenuPermissionDto, string clientId)
        {
            var roleMenu = _mapper.Map<RoleMenuPermission>(updateRoleMenuPermissionDto);
            roleMenu.ClientId = int.Parse(clientId);
            await _roleMenuRepository.UpdateAsync(roleMenu);
        }
        public async Task<List<string>> GetSidebarMenusByUserIdAsync(string empCode)
        {
            var user = await _authRepository.GetByIdAsync(u => u.EmpCode == empCode);
            return await _roleMenuRepository.GetSidebarMenusByUserIdAsync(user.UserId);
        }

        public async Task<bool> DeleteByRoleIdAsync(int roleId)
        {
            var roleMenus = await _roleMenuRepository.GetAllAsync(x => x.RoleId == roleId);

            if (roleMenus == null || !roleMenus.Any())
            {
                return false;
            }

            await _roleMenuRepository.DeleteRoleMenusAsync(roleMenus);

            return true;
        }
    }
}

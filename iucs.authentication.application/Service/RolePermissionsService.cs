using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.RolePermission;
using iucs.authentication.application.Dto.UserPermission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IRolePermissionsService
    {
        Task<RolePermissionDto> CreateAsync(CreateRolePermissionDto createPermissionDto, string clientId);
        Task<IEnumerable<RolePermissionDto>> GetAllAsync();
        Task<RolePermissionDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateRolePermissionDto updateUsersDTO, string clientId);
        Task DeleteAsync(int id);
        Task<bool> DeleteByUserIdAsync(int userId);
    }
    public class RolePermissionsService : IRolePermissionsService
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IMapper _mapper;

        public RolePermissionsService(IMapper mapper, IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }

        public async Task<RolePermissionDto> CreateAsync(CreateRolePermissionDto createPermissionDto, string clientId)
        {
            var users = _mapper.Map<RolePermission>(createPermissionDto);
            users.ClientId = int.Parse(clientId);

            var permissionEntity = await _rolePermissionRepository.CreateAsync(users);
            var entity = _mapper.Map<RolePermissionDto>(permissionEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _rolePermissionRepository.GetByIdAsync(x => x.ApplicationId == id);
            await _rolePermissionRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<RolePermissionDto>> GetAllAsync()
        {
            var users = await _rolePermissionRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<RolePermissionDto>>(users);
        }
        public async Task<RolePermissionDto> GetByIdAsync(int id)
        {
            var users = await _rolePermissionRepository.GetByIdAsync(x => x.ApplicationId == id);
            return _mapper.Map<RolePermissionDto>(users);
        }
        public async Task UpdateAsync(UpdateRolePermissionDto updatePermissionDto, string clientId)
        {
            var users = _mapper.Map<RolePermission>(updatePermissionDto);
            users.ClientId = int.Parse(clientId);
            await _rolePermissionRepository.UpdateAsync(users);
        }
        public async Task<bool> DeleteByUserIdAsync(int roleId)
        {
            var roleModules = await _rolePermissionRepository.GetAllAsync(x => x.RoleId == roleId);

            if (roleModules == null || !roleModules.Any())
            {
                return false;
            }

            foreach (var roleModule in roleModules)
            {
                await _rolePermissionRepository.DeleteAsync(roleModule);
            }

            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.UserPermission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IUserPermissionService
    {
        Task<UserPermissionDto> CreateAsync(CreateUserPermissionDto createPermissionDto, string clientId);
        Task<IEnumerable<UserPermissionDto>> GetAllAsync();
        Task<UserPermissionDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateUserPermissionDto updateUsersDTO, string clientId);
        Task DeleteAsync(int id);
        Task<bool> DeleteByUserIdAsync(int userId);
    }
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IUserPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public UserPermissionService(IMapper mapper, IUserPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<UserPermissionDto> CreateAsync(CreateUserPermissionDto createPermissionDto, string clientId)
        {
            var users = _mapper.Map<UserPermission>(createPermissionDto);
            users.ClientId = int.Parse(clientId);

            var permissionEntity = await _permissionRepository.CreateAsync(users);
            var entity = _mapper.Map<UserPermissionDto>(permissionEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _permissionRepository.GetByIdAsync(x => x.ProjectId == id);
            await _permissionRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<UserPermissionDto>> GetAllAsync()
        {
            var users = await _permissionRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<UserPermissionDto>>(users);
        }
        public async Task<UserPermissionDto> GetByIdAsync(int id)
        {
            var users = await _permissionRepository.GetByIdAsync(x => x.ProjectId == id);
            return _mapper.Map<UserPermissionDto>(users);
        }
        public async Task UpdateAsync(UpdateUserPermissionDto updatePermissionDto, string clientId)
        {
            var users = _mapper.Map<UserPermission>(updatePermissionDto);
            users.ClientId = int.Parse(clientId);
            await _permissionRepository.UpdateAsync(users);
        }
        public async Task<bool> DeleteByUserIdAsync(int userId)
        {
            var roleModules = await _permissionRepository.GetAllAsync(x => x.UserId == userId);

            if (roleModules == null || !roleModules.Any())
            {
                return false;
            }

            foreach (var roleModule in roleModules)
            {
                await _permissionRepository.DeleteAsync(roleModule);
            }

            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Module;
using iucs.authentication.application.Dto.ModulePermission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IModulePermissionService
    {
        Task<ModulePermissionDto> CreateAsync(CreateModulePermissionDto createModulePermissionDto, string clientId);
        Task<IEnumerable<ModulePermissionDto>> GetAllAsync();
        Task<ModulePermissionDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateModulePermissionDto updateUsersDTO, string clientId);
        Task DeleteAsync(int id);
    }
    public class ModulePermissionService : IModulePermissionService
    {
        private readonly IModulePermissionRepository _modulePermissionRepository;
        private readonly IMapper _mapper;

        public ModulePermissionService(IMapper mapper, IModulePermissionRepository modulePermissionRepository)
        {
            _modulePermissionRepository = modulePermissionRepository;
            _mapper = mapper;
        }

        public async Task<ModulePermissionDto> CreateAsync(CreateModulePermissionDto createModulePermissionDto, string clientId)
        {
            var users = _mapper.Map<UserModulePermission>(createModulePermissionDto);
            users.ClientId = int.Parse(clientId);
            var roleEntity = await _modulePermissionRepository.CreateAsync(users);
            var entity = _mapper.Map<ModulePermissionDto>(roleEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _modulePermissionRepository.GetByIdAsync(x => x.ModuleId == id);
            await _modulePermissionRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<ModulePermissionDto>> GetAllAsync()
        {
            var users = await _modulePermissionRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<ModulePermissionDto>>(users);
        }
        public async Task<ModulePermissionDto> GetByIdAsync(int id)
        {
            var users = await _modulePermissionRepository.GetByIdAsync(x => x.ModuleId == id);
            return _mapper.Map<ModulePermissionDto>(users);
        }
        public async Task UpdateAsync(UpdateModulePermissionDto updateModulePermissionDto, string clientId)
        {
            var users = _mapper.Map<UserModulePermission>(updateModulePermissionDto);
            users.ClientId = int.Parse(clientId);
            await _modulePermissionRepository.UpdateAsync(users);
        }
    }
}

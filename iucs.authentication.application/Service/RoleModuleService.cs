using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.ModulePermission;
using iucs.authentication.application.Dto.RoleModulePermission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace iucs.authentication.application.Service
{
    public interface IRoleModuleService
    {
        Task<RoleModuleDto> CreateAsync(CreateRoleModuleDto createRoleModuleDto, string clientId);
        Task<IEnumerable<RoleModuleDto>> GetAllAsync();
        Task<RoleModuleDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateRoleModuleDto updateRoleModuleDto, string clientId);
        Task DeleteAsync(int id);
        Task<bool> DeleteByRoleIdAsync(int roleId);
    }
    public class RoleModuleService : IRoleModuleService
    {
        private readonly IRoleModuleRepository _roleModuleRepository;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMapper _mapper;

        public RoleModuleService(IMapper mapper, IRoleModuleRepository roleModuleRepository, IServiceScopeFactory scopeFactory)
        {
            _roleModuleRepository = roleModuleRepository;
            _mapper = mapper;
            _scopeFactory = scopeFactory;
        }

        //public async Task<RoleModuleDto> CreateAsync(CreateRoleModuleDto createRoleModuleDto)
        //{
        //    var roleModule = _mapper.Map<RoleModulePermission>(createRoleModuleDto);

        //    var roleEntity = await _roleModuleRepository.CreateAsync(roleModule);
        //    var entity = _mapper.Map<RoleModuleDto>(roleEntity);

        //    return entity;
        //}
        public async Task<RoleModuleDto> CreateAsync(CreateRoleModuleDto dto, string clientId)
        {
            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IRoleModuleRepository>();

            var entity = new RoleModulePermission
            {
                RoleId = dto.RoleId,
                ModuleId = dto.ModuleId,
                PermissionId = dto.PermissionId,
                ClientId = int.Parse(clientId)
            };

            var saved = await repository.AddAsync(entity);

            return new RoleModuleDto
            {
                RoleModulePermissionId = saved.RoleModulePermissionId,
                RoleId = saved.RoleId,
                ModuleId = saved.ModuleId,
                PermissionId = saved.PermissionId
            };
        }
        public async Task DeleteAsync(int id)
        {
            var roleModule = await _roleModuleRepository.GetByIdAsync(x => x.RoleModulePermissionId == id);
            await _roleModuleRepository.DeleteAsync(roleModule);
        }
        public async Task<IEnumerable<RoleModuleDto>> GetAllAsync()
        {
            var roleModule = await _roleModuleRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<RoleModuleDto>>(roleModule);
        }
        public async Task<RoleModuleDto> GetByIdAsync(int id)
        {
            var roleModule = await _roleModuleRepository.GetByIdAsync(x => x.RoleModulePermissionId == id);
            return _mapper.Map<RoleModuleDto>(roleModule);
        }
        public async Task UpdateAsync(UpdateRoleModuleDto updateRoleModuleDto, string clientId)
        {
            var roleModule = _mapper.Map<RoleModulePermission>(updateRoleModuleDto);
            roleModule.ClientId = int.Parse(clientId);
            await _roleModuleRepository.UpdateAsync(roleModule);
        }
        public async Task<bool> DeleteByRoleIdAsync(int roleId)
        {
            var roleModules = await _roleModuleRepository.GetAllAsync(x => x.RoleId == roleId);

            if (roleModules == null || !roleModules.Any())
            {
                return false;
            }

            //var deleteTasks = roleModules
            //    .Where(rm => rm != null)
            //    .Select(rm => _roleModuleRepository.DeleteAsync(rm));

            //await Task.WhenAll(deleteTasks);
            await _roleModuleRepository.DeleteRoleModulesAsync(roleModules);

            return true;
        }
    }
}

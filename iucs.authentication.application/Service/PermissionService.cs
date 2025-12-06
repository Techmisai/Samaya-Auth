using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Permission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IPermissionService
    {
        Task<PermissionDto> CreateAsync(CreatePermissionDto createPermissionDto);
        Task<IEnumerable<PermissionDto>> GetAllAsync();
        Task<PermissionDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdatePermissionDto updateUsersDTO);
        Task DeleteAsync(int id);
    }
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IMapper _mapper;

        public PermissionService(IMapper mapper, IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<PermissionDto> CreateAsync(CreatePermissionDto createPermissionDto)
        {
            var users = _mapper.Map<Permission>(createPermissionDto);

            var permissionEntity = await _permissionRepository.CreateAsync(users);
            var entity = _mapper.Map<PermissionDto>(permissionEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _permissionRepository.GetByIdAsync(x => x.PermissionId == id);
            await _permissionRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<PermissionDto>> GetAllAsync()
        {
            var users = await _permissionRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<PermissionDto>>(users);
        }
        public async Task<PermissionDto> GetByIdAsync(int id)
        {
            var users = await _permissionRepository.GetByIdAsync(x => x.PermissionId == id);
            return _mapper.Map<PermissionDto>(users);
        }
        public async Task UpdateAsync(UpdatePermissionDto updatePermissionDto)
        {
            var users = _mapper.Map<Permission>(updatePermissionDto);
            await _permissionRepository.UpdateAsync(users);
        }
    }
}

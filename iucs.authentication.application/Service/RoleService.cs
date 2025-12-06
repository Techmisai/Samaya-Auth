using AutoMapper;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;
using Microsoft.Extensions.Configuration;

namespace iucs.authentication.application.Service
{
    public interface IRoleService
    {
        Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto);
        Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<RoleDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateRoleDto updateUsersDTO);
        Task DeleteAsync(int id);
    }
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IMapper mapper, IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto)
        {
            var users = _mapper.Map<Role>(createRoleDto);

            var roleEntity = await _roleRepository.CreateAsync(users);
            var entity = _mapper.Map<RoleDto>(roleEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _roleRepository.GetByIdAsync(x => x.RoleId == id);
            await _roleRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var users = await _roleRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<RoleDto>>(users);
        }
        public async Task<RoleDto> GetByIdAsync(int id)
        {
            var users = await _roleRepository.GetByIdAsync(x => x.RoleId == id);
            return _mapper.Map<RoleDto>(users);
        }
        public async Task UpdateAsync(UpdateRoleDto updateUsersDTO)
        {
            var users = _mapper.Map<Role>(updateUsersDTO);
            await _roleRepository.UpdateAsync(users);
        }
    }
}

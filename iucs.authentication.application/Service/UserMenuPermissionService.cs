using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.UserMenuPermission;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IUserMenuPermissionService
    {
        Task<UserMenuPermissionDto> CreateAsync(CreateUserMenuPermissionDto createUserMenuPermissionDto, string clientId);
        Task<IEnumerable<UserMenuPermissionDto>> GetAllAsync();
        Task<UserMenuPermissionDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateUserMenuPermissionDto updateUserMenuDto, string clientId);
        Task DeleteAsync(int id);
    }
    public class UserMenuPermissionService : IUserMenuPermissionService
    {
        private readonly IUserMenuRepository _userMenuRepository;
        private readonly IMapper _mapper;

        public UserMenuPermissionService(IMapper mapper, IUserMenuRepository userMenuRepository)
        {
            _userMenuRepository = userMenuRepository;
            _mapper = mapper;
        }

        public async Task<UserMenuPermissionDto> CreateAsync(CreateUserMenuPermissionDto createUserMenuPermissionDto, string clientId)
        {
            var userMenu = _mapper.Map<UserMenuPermission>(createUserMenuPermissionDto);

            try
            {
                var userMenuEntity = await _userMenuRepository.CreateAsync(userMenu);
                userMenuEntity.ClientId = int.Parse(clientId);
                var entity = _mapper.Map<UserMenuPermissionDto>(userMenuEntity);

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create module");
            }
        }
        public async Task DeleteAsync(int id)
        {
            var userMenu = await _userMenuRepository.GetByIdAsync(x => x.UserMenuPermissionId == id);
            await _userMenuRepository.DeleteAsync(userMenu);
        }
        public async Task<IEnumerable<UserMenuPermissionDto>> GetAllAsync()
        {
            var userMenu = await _userMenuRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<UserMenuPermissionDto>>(userMenu);
        }
        public async Task<UserMenuPermissionDto> GetByIdAsync(int id)
        {
            var userMenu = await _userMenuRepository.GetByIdAsync(x => x.UserMenuPermissionId == id);
            return _mapper.Map<UserMenuPermissionDto>(userMenu);
        }
        public async Task UpdateAsync(UpdateUserMenuPermissionDto updateUserMenuPermissionDto, string clientId)
        {
            var userMenu = _mapper.Map<UserMenuPermission>(updateUserMenuPermissionDto);
            userMenu.ClientId = int.Parse(clientId);
            await _userMenuRepository.UpdateAsync(userMenu);
        }
    }
}

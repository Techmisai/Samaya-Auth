using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.Module;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IMenuService
    {
        Task<MenuDto> CreateAsync(CreateMenuDto createMenuDto);
        Task<IEnumerable<MenuDto>> GetAllAsync();
        Task<MenuDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateMenuDto updateUsersDTO);
        Task DeleteAsync(int id);
    }
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;

        public MenuService(IMapper mapper, IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<MenuDto> CreateAsync(CreateMenuDto createMenuDto)
        {
            var menus = _mapper.Map<Menu>(createMenuDto);

            try
            {
                var menuEntity = await _menuRepository.CreateAsync(menus);
                var entity = _mapper.Map<MenuDto>(menuEntity);

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create module");
            }
        }
        public async Task DeleteAsync(int id)
        {
            var menus = await _menuRepository.GetByIdAsync(x => x.MenuId == id);
            await _menuRepository.DeleteAsync(menus);
        }
        public async Task<IEnumerable<MenuDto>> GetAllAsync()
        {
            var menus = await _menuRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<MenuDto>>(menus);
        }
        public async Task<MenuDto> GetByIdAsync(int id)
        {
            var menus = await _menuRepository.GetByIdAsync(x => x.MenuId == id);
            return _mapper.Map<MenuDto>(menus);
        }
        public async Task UpdateAsync(UpdateMenuDto updateMenuDto)
        {
            var menus = _mapper.Map<Menu>(updateMenuDto);
            await _menuRepository.UpdateAsync(menus);
        }
    }
}

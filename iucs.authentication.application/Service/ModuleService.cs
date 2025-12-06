using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Module;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IModuleService
    {
        Task<ModuleDto> CreateAsync(CreateModuleDto createModuleDto, string clientId);
        Task<IEnumerable<ModuleDto>> GetAllAsync();
        Task<ModuleDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateModuleDto updateUsersDTO, string clientId);
        Task DeleteAsync(int id);
    }
    public class ModuleService : IModuleService
    {
        private readonly IModuleRepository _moduleRepository;
        private readonly IMapper _mapper;

        public ModuleService(IMapper mapper, IModuleRepository moduleRepository)
        {
            _moduleRepository = moduleRepository;
            _mapper = mapper;
        }

        public async Task<ModuleDto> CreateAsync(CreateModuleDto createModuleDto, string clientId)
        {
            var users = _mapper.Map<Module>(createModuleDto);

            try
            {
                users.ClientId = int.Parse(clientId);
                var roleEntity = await _moduleRepository.CreateAsync(users);
                var entity = _mapper.Map<ModuleDto>(roleEntity);

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create module");
            }
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _moduleRepository.GetByIdAsync(x => x.ModuleId == id);
            await _moduleRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<ModuleDto>> GetAllAsync()
        {
            var users = await _moduleRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<ModuleDto>>(users);
        }
        public async Task<ModuleDto> GetByIdAsync(int id)
        {
            var users = await _moduleRepository.GetByIdAsync(x => x.ModuleId == id);
            return _mapper.Map<ModuleDto>(users);
        }
        public async Task UpdateAsync(UpdateModuleDto updateModuleDto, string clientId)
        {
            var users = _mapper.Map<Module>(updateModuleDto);
            users.ClientId = int.Parse(clientId);
            await _moduleRepository.UpdateAsync(users);
        }
    }
}

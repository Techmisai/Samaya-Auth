using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.Configration;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace iucs.authentication.application.Service
{
    public interface IConfigrationService
    {
        Task<ConfigrationDto> CreateAsync(CreateConfigrationDto createonfigrationDto);
        Task<IEnumerable<ConfigrationDto>> GetAllAsync();
        Task<Configration> GetByIdAsync(int id);
        //Task UpdateAsync(ConfigrationDto updateonfigrationDto);
        Task UpdateAsync(Configration configration);
        Task DeleteAsync(int id);
    }
    public class ConfigrationService : IConfigrationService
    {
        private readonly IConfigrationRepository _configrationRepository;
        private readonly IMapper _mapper;

        public ConfigrationService(IMapper mapper, IConfigrationRepository configrationRepository)
        {
            _configrationRepository = configrationRepository;
            _mapper = mapper;
        }

        public async Task<ConfigrationDto> CreateAsync(CreateConfigrationDto createonfigrationDto)
        {
            var users = _mapper.Map<Configration>(createonfigrationDto);

            var projectEntity = await _configrationRepository.CreateAsync(users);
            var entity = _mapper.Map<ConfigrationDto>(projectEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _configrationRepository.GetByIdAsync(x => x.Id == id);
            await _configrationRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<ConfigrationDto>> GetAllAsync()
        {
            var users = await _configrationRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<ConfigrationDto>>(users);
        }
        public async Task<Configration> GetByIdAsync(int id)
        {
            var users = await _configrationRepository.GetByIdAsync(x => x.Id == id);
            return users;
        }
        //public async Task UpdateAsync(ConfigrationDto updateconfigrationDto)
        //{
        //    var users = _mapper.Map<Configration>(updateconfigrationDto);
        //    await _configrationRepository.UpdateAsync(users);
        //}
        public async Task UpdateAsync(Configration updateconfigration)
        {
            //var configration = _mapper.Map<Configration>(updateconfigration);
            await _configrationRepository.UpdateAsync(updateconfigration);
        }
        public async Task UpdateAsync(int id, UpdateConfigrationDto updateDto)
        {
            var existingConfig = await _configrationRepository.GetByIdAsync(c => c.Id == id);
            if (existingConfig == null)
            {
                throw new Exception("Configration not found.");
            }

            _mapper.Map(updateDto, existingConfig);

            await _configrationRepository.UpdateAsync(existingConfig);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;

namespace iucs.authentication.application.Service
{
    public interface IApplicationService
    {
        Task<ApplicationDto> CreateAsync(CreateApplicationDto createProjectDto, string clientId);
        Task<IEnumerable<ApplicationDto>> GetAllAsync();
        Task<ApplicationDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateApplicationDto updateUsersDTO, string clientId);
        Task DeleteAsync(int id);
        Task<ApplicationDto> GetIdByName(string selectedProjects);
    }
    public class ApplicationService : IApplicationService
    {
        private readonly IApplicationRepository _projectRepository;
        private readonly IMapper _mapper;

        public ApplicationService(IMapper mapper, IApplicationRepository projectRepository)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<ApplicationDto> CreateAsync(CreateApplicationDto createProjectDto, string clientId)
        {
            var users = _mapper.Map<Application>(createProjectDto);
            users.ClientId = int.Parse(clientId);
            var projectEntity = await _projectRepository.CreateAsync(users);
            var entity = _mapper.Map<ApplicationDto>(projectEntity);

            return entity;
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _projectRepository.GetByIdAsync(x => x.ProjectId == id);
            await _projectRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<ApplicationDto>> GetAllAsync()
        {
            var users = await _projectRepository.GetAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<ApplicationDto>>(users);
        }
        public async Task<ApplicationDto> GetByIdAsync(int id)
        {
            var users = await _projectRepository.GetByIdAsync(x => x.ProjectId == id);
            return _mapper.Map<ApplicationDto>(users);
        }
        public async Task UpdateAsync(UpdateApplicationDto updateProjectDTO, string clientId)
        {
            var users = _mapper.Map<Application>(updateProjectDTO);
            users.ClientId = int.Parse(clientId);
            await _projectRepository.UpdateAsync(users);
        }
        public async Task<ApplicationDto> GetIdByName(string selectedProjects)
        {
            var project = await _projectRepository.GetByIdAsync(x => x.ProjectName.ToLower() == selectedProjects.ToLower());
            return _mapper.Map<ApplicationDto>(project);
        }
    }
}

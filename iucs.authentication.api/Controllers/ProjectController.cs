using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Service;
using iucs.authentication.domain.Entity.Masters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace iucs.authentication.api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IApplicationService _projectService;
        private readonly IDistributedCache _cache;

        public ProjectController(IApplicationService projectService, IDistributedCache cache)
        {
            _projectService = projectService;
            _cache = cache;
        }
        [Authorize]
        [HttpPost("create/project")]
        public async Task<ActionResult<ApplicationDto>> Create([FromBody] CreateApplicationDto createProjectDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                var user = await _projectService.CreateAsync(createProjectDto, clientIdClaim);

                await _cache.RemoveAsync("application");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/project")]
        public async Task<ActionResult<ApplicationDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"application_{id}";

                var cachedapplication = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedapplication))
                {
                    var application = JsonConvert.DeserializeObject<ApplicationDto>(cachedapplication);
                    return Ok(application);
                }

                var user = await _projectService.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                var serializedapplication = JsonConvert.SerializeObject(user);
                await _cache.SetStringAsync(cacheKey, serializedapplication, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("edit/project")]
        public async Task<ActionResult<ApplicationDto>> Update(int userid, UpdateApplicationDto updateProjectDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _projectService.GetByIdAsync(userid);
                if (user == null)
                {
                    return NotFound();
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                await _projectService.UpdateAsync(updateProjectDto, clientIdClaim);

                await _cache.RemoveAsync($"application_{userid}");
                await _cache.RemoveAsync("application");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/project/{userid}")]
        public async Task<ActionResult<ApplicationDto>> Delete(int userid)
        {
            try
            {
                if (userid == null)
                {
                    return BadRequest();
                }

                var user = await _projectService.GetByIdAsync(userid);

                if (user == null)
                {
                    return NotFound();
                }
                await _projectService.DeleteAsync(userid);

                await _cache.RemoveAsync($"application_{userid}");
                await _cache.RemoveAsync("application");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/project")]
        public async Task<ActionResult<ApplicationDto>> Getall()
        {
            try
            {
                var cachedApplications = await _cache.GetStringAsync("application");

                if (!string.IsNullOrEmpty(cachedApplications))
                {
                    var applications = JsonConvert.DeserializeObject<List<ApplicationDto>>(cachedApplications);
                    return Ok(applications);
                }

                var user = await _projectService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedApplication = JsonConvert.SerializeObject(user);
                    await _cache.SetStringAsync("application", serializedApplication, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });

                    return Ok(user);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}

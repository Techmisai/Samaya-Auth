using iucs.authentication.application.Dto.ModulePermission;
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
    public class ModulePermissionController : ControllerBase
    {
        private readonly IModulePermissionService _modulePermissionService;
        private readonly IDistributedCache _cache;
        public ModulePermissionController(IModulePermissionService modulePermissionService, IDistributedCache cache)
        {
            _modulePermissionService = modulePermissionService;
            _cache = cache;
        }
        [Authorize]
        [HttpPost("create/modulepermission")]
        public async Task<ActionResult<ModulePermissionDto>> Create([FromBody] CreateModulePermissionDto createModulePermissionDto)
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
                var user = await _modulePermissionService.CreateAsync(createModulePermissionDto, clientIdClaim);

                await _cache.RemoveAsync("modulePermission");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/modulepermission/{id}")]
        public async Task<ActionResult<ModulePermissionDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"modulePermission_{id}";

                var cachedmodulePermission = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedmodulePermission))
                {
                    var modulePermission = JsonConvert.DeserializeObject<ModulePermissionDto>(cachedmodulePermission);
                    return Ok(modulePermission);
                }

                var user = await _modulePermissionService.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                var serializedModulePermissionDto = JsonConvert.SerializeObject(user);
                await _cache.SetStringAsync(cacheKey, serializedModulePermissionDto, new DistributedCacheEntryOptions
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
        [HttpPut("edit/modulepermission/{userid}")]
        public async Task<ActionResult<ModulePermissionDto>> Update(int userid, UpdateModulePermissionDto updateModulePermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _modulePermissionService.GetByIdAsync(userid);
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
                await _modulePermissionService.UpdateAsync(updateModulePermissionDto, clientIdClaim);

                await _cache.RemoveAsync($"modulePermission_{userid}");
                await _cache.RemoveAsync("modulePermission");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/modulepermission/{userid}")]
        public async Task<ActionResult<ModulePermissionDto>> Delete(int userid)
        {
            try
            {
                if (userid == null)
                {
                    return BadRequest();
                }

                var user = await _modulePermissionService.GetByIdAsync(userid);

                if (user == null)
                {
                    return NotFound();
                }
                await _modulePermissionService.DeleteAsync(userid);

                await _cache.RemoveAsync($"modulePermission_{userid}");
                await _cache.RemoveAsync("modulePermission");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/modulepermission")]
        public async Task<ActionResult<ModulePermissionDto>> Getall()
        {
            try
            {
                var cachedmodulePermission = await _cache.GetStringAsync("modulePermission");

                if (!string.IsNullOrEmpty(cachedmodulePermission))
                {
                    var modulePermissions = JsonConvert.DeserializeObject<List<ModulePermissionDto>>(cachedmodulePermission);
                    return Ok(modulePermissions);
                }

                var user = await _modulePermissionService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedmodulePermissions = JsonConvert.SerializeObject(user);
                    await _cache.SetStringAsync("modulePermission", serializedmodulePermissions, new DistributedCacheEntryOptions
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

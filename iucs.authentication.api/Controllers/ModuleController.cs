using iucs.authentication.application.Dto.Module;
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
    public class ModuleController : ControllerBase
    {
        private readonly IModuleService _moduleService;
        private readonly IDistributedCache _cache;

        public ModuleController(IModuleService moduleService, IDistributedCache cache)
        {
            _moduleService = moduleService;
            _cache = cache;
        }
        [Authorize]
        [HttpPost("create/module")]
        public async Task<ActionResult<ModuleDto>> Create([FromBody] CreateModuleDto createModuleDto)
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
                var user = await _moduleService.CreateAsync(createModuleDto, clientIdClaim);

                await _cache.RemoveAsync("biometricDevices");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/module/{id}")]
        public async Task<ActionResult<ModuleDto>> GetyById(int userid)
        {
            try
            {
                var cacheKey = $"module_{userid}";

                var cachedModule = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedModule))
                {
                    var biometricDevice = JsonConvert.DeserializeObject<ModuleDto>(cachedModule);
                    return Ok(biometricDevice);
                }

                var user = await _moduleService.GetByIdAsync(userid);
                if (user == null)
                {
                    return NotFound();
                }
                var serializedModule = JsonConvert.SerializeObject(user);
                await _cache.SetStringAsync(cacheKey, serializedModule, new DistributedCacheEntryOptions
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
        [HttpPut("edit/module")]
        public async Task<ActionResult<ModuleDto>> Update(int userid, UpdateModuleDto updateModuleDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _moduleService.GetByIdAsync(userid);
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
                await _moduleService.UpdateAsync(updateModuleDto, clientIdClaim);

                await _cache.RemoveAsync($"module_{userid}");
                await _cache.RemoveAsync("module");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/module/{userid}")]
        public async Task<ActionResult<ModuleDto>> Delete(int userid)
        {
            try
            {
                if (userid == null)
                {
                    return BadRequest();
                }

                var user = await _moduleService.GetByIdAsync(userid);

                if (user == null)
                {
                    return NotFound();
                }
                await _moduleService.DeleteAsync(userid);

                await _cache.RemoveAsync($"module_{userid}");
                await _cache.RemoveAsync("module");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/module")]
        public async Task<ActionResult<ModuleDto>> Getall()
        {
            try
            {
                var cachedModule = await _cache.GetStringAsync("module");

                if (!string.IsNullOrEmpty(cachedModule))
                {
                    var biometricDevices = JsonConvert.DeserializeObject<List<ModuleDto>>(cachedModule);
                    return Ok(biometricDevices);
                }

                var user = await _moduleService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedModule = JsonConvert.SerializeObject(user);
                    await _cache.SetStringAsync("module", serializedModule, new DistributedCacheEntryOptions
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

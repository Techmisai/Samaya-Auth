using iucs.authentication.application.Dto.Permission;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Dto.UserPermission;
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
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;
        private readonly IDistributedCache _cache;
        public PermissionController(IPermissionService permissionService, IDistributedCache cache)
        {
            _permissionService = permissionService;
            _cache = cache;
        }
        [HttpPost("create/permission")]
        public async Task<ActionResult<PermissionDto>> Create([FromBody] CreatePermissionDto createPermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                var user = await _permissionService.CreateAsync(createPermissionDto);

                await _cache.RemoveAsync("permission");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/permission")]
        public async Task<ActionResult<PermissionDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"permission_{id}";

                var cachedPermission = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedPermission))
                {
                    var permission = JsonConvert.DeserializeObject<PermissionDto>(cachedPermission);
                    return Ok(permission);
                }

                var user = await _permissionService.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                var serializedPermission = JsonConvert.SerializeObject(user);
                await _cache.SetStringAsync(cacheKey, serializedPermission, new DistributedCacheEntryOptions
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
        [HttpPut("edit/permission")]
        public async Task<ActionResult<PermissionDto>> Update(int userid, UpdatePermissionDto updatePermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _permissionService.GetByIdAsync(userid);
                if (user == null)
                {
                    return NotFound();
                }
                await _permissionService.UpdateAsync(updatePermissionDto);

                await _cache.RemoveAsync($"permission_{userid}");
                await _cache.RemoveAsync("permission");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/permission/{userid}")]
        public async Task<ActionResult<PermissionDto>> Delete(int userid)
        {
            try
            {
                if (userid == null)
                {
                    return BadRequest();
                }

                var user = await _permissionService.GetByIdAsync(userid);

                if (user == null)
                {
                    return NotFound();
                }
                await _permissionService.DeleteAsync(userid);

                await _cache.RemoveAsync($"permission_{userid}");
                await _cache.RemoveAsync("permission");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/permission")]
        public async Task<ActionResult<PermissionDto>> Getall()
        {
            try
            {
                var cachedPermission = await _cache.GetStringAsync("permission");

                if (!string.IsNullOrEmpty(cachedPermission))
                {
                    var permission = JsonConvert.DeserializeObject<List<PermissionDto>>(cachedPermission);
                    return Ok(permission);
                }

                var user = await _permissionService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedPermission = JsonConvert.SerializeObject(user);
                    await _cache.SetStringAsync("permission", serializedPermission, new DistributedCacheEntryOptions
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

using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Dto.User;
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
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IDistributedCache _cache;

        public RoleController(IRoleService roleService, IDistributedCache cache)
        {
            _roleService = roleService;
            _cache = cache;
        }
        [HttpPost("create/role")]
        public async Task<ActionResult<RoleDto>> Create([FromBody] CreateRoleDto createRoleDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                var user = await _roleService.CreateAsync(createRoleDto);

                await _cache.RemoveAsync("role");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/role")]
        public async Task<ActionResult<RoleDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"role_{id}";

                var cachedRole = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedRole))
                {
                    var role = JsonConvert.DeserializeObject<RoleDto>(cachedRole);
                    return Ok(role);
                }

                var user = await _roleService.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                var serializedRole = JsonConvert.SerializeObject(user);
                await _cache.SetStringAsync(cacheKey, serializedRole, new DistributedCacheEntryOptions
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
        [HttpPut("edit/role")]
        public async Task<ActionResult<RoleDto>> Update(int userid, UpdateRoleDto updateRoleDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _roleService.GetByIdAsync(userid);
                if (user == null)
                {
                    return NotFound();
                }
                await _roleService.UpdateAsync(updateRoleDto);

                await _cache.RemoveAsync($"role_{userid}");
                await _cache.RemoveAsync("role");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/role/{id}")]
        public async Task<ActionResult<RoleDto>> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }

                var user = await _roleService.GetByIdAsync(id);

                if (user == null)
                {
                    return NotFound();
                }
                await _roleService.DeleteAsync(id);

                await _cache.RemoveAsync($"role_{id}");
                await _cache.RemoveAsync("role");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/role")]
        public async Task<ActionResult<RoleDto>> Getall()
        {
            try
            {
                var cachedRole = await _cache.GetStringAsync("role");

                if (!string.IsNullOrEmpty(cachedRole))
                {
                    var roles = JsonConvert.DeserializeObject<List<RoleDto>>(cachedRole);
                    return Ok(roles);
                }

                var user = await _roleService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedRoles = JsonConvert.SerializeObject(user);
                    await _cache.SetStringAsync("role", serializedRoles, new DistributedCacheEntryOptions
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

using iucs.authentication.application.Dto.RolePermission;
using iucs.authentication.application.Dto.UserPermission;
using iucs.authentication.application.Service;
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
    public class RolePermissionController : ControllerBase
    {
        private readonly IRolePermissionsService _rolePermissionsService;
        private readonly IDistributedCache _cache;

        public RolePermissionController(IRolePermissionsService rolePermissionsService, IDistributedCache cache)
        {
            _rolePermissionsService = rolePermissionsService;
            _cache = cache;
        }
        [Authorize]
        [HttpPost("create/rolepermission")]
        public async Task<ActionResult<RolePermissionDto>> Create([FromBody] CreateRolePermissionDto createRolePermissionDto)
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
                var role = await _rolePermissionsService.CreateAsync(createRolePermissionDto, clientIdClaim);

                await _cache.RemoveAsync("rolePermission");

                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/rolepermission/{id}")]
        public async Task<ActionResult<RolePermissionDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"rolePermission_{id}";

                var cachedUserPermission = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedUserPermission))
                {
                    var userPermission = JsonConvert.DeserializeObject<RolePermissionDto>(cachedUserPermission);
                    return Ok(userPermission);
                }

                var role = await _rolePermissionsService.GetByIdAsync(id);
                if (role == null)
                {
                    return NotFound();
                }
                var serializedUserPermission = JsonConvert.SerializeObject(role);
                await _cache.SetStringAsync(cacheKey, serializedUserPermission, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });
                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("edit/rolepermission/{id}")]
        public async Task<ActionResult<RolePermissionDto>> Update(int id, UpdateRolePermissionDto updateRolePermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var role = await _rolePermissionsService.GetByIdAsync(id);
                if (role == null)
                {
                    return NotFound();
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                await _rolePermissionsService.UpdateAsync(updateRolePermissionDto, clientIdClaim);

                await _cache.RemoveAsync($"rolePermission_{id}");
                await _cache.RemoveAsync("rolePermission");

                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/rolepermission/{id}")]
        public async Task<ActionResult<RolePermissionDto>> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }

                var role = await _rolePermissionsService.GetByIdAsync(id);

                if (role == null)
                {
                    return NotFound();
                }
                await _rolePermissionsService.DeleteAsync(id);

                await _cache.RemoveAsync($"rolePermission_{id}");
                await _cache.RemoveAsync("rolePermission");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/rolepermission")]
        public async Task<ActionResult<RolePermissionDto>> Getall()
        {
            try
            {
                var cachedrolePermissions = await _cache.GetStringAsync("rolePermission");

                if (!string.IsNullOrEmpty(cachedrolePermissions))
                {
                    var userPermission = JsonConvert.DeserializeObject<List<RolePermissionDto>>(cachedrolePermissions);
                    return Ok(userPermission);
                }

                var role = await _rolePermissionsService.GetAllAsync();
                if (role == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedrolePermissions = JsonConvert.SerializeObject(role);
                    await _cache.SetStringAsync("rolePermission", serializedrolePermissions, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });

                    return Ok(role);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("bulk/delete/rolepermission/{userId}")]
        public async Task<IActionResult> DeleteAllPermissionByRoleId(int roleId)
        {
            var result = await _rolePermissionsService.DeleteByUserIdAsync(roleId);

            if (!result)
            {
                return NotFound($"No permissions found for RoleId: {roleId}");
            }

            return Ok($"All permissions for RoleId: {roleId} have been deleted.");
        }
    }
}

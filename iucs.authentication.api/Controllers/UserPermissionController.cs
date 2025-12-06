using iucs.authentication.application.Dto.Role;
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
    public class UserPermissionController : ControllerBase
    {
        private readonly IUserPermissionService _userPermissionService;
        private readonly IDistributedCache _cache;

        public UserPermissionController(IUserPermissionService userPermissionService, IDistributedCache cache)
        {
            _userPermissionService = userPermissionService;
            _cache = cache;
        }
        [HttpPost("create/userpermission")]
        public async Task<ActionResult<UserPermissionDto>> Create([FromBody] CreateUserPermissionDto createUserPermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                
                // var user = await _userPermissionService.CreateAsync(createUserPermissionDto);
                var clientIdClaim = User.FindFirst("ClientId")?.Value;

                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                
                var clientId = Guid.Parse(clientIdClaim);

                var user = await _userPermissionService.CreateAsync(createUserPermissionDto, clientIdClaim);


                await _cache.RemoveAsync("userPermission");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/userpermission/{id}")]
        public async Task<ActionResult<UserPermissionDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"userPermission_{id}";

                var cachedUserPermission = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedUserPermission))
                {
                    var userPermission = JsonConvert.DeserializeObject<UserPermissionDto>(cachedUserPermission);
                    return Ok(userPermission);
                }

                var user = await _userPermissionService.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }
                var serializedUserPermission = JsonConvert.SerializeObject(user);
                await _cache.SetStringAsync(cacheKey, serializedUserPermission, new DistributedCacheEntryOptions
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
        [HttpPut("edit/userpermission/{id}")]
        public async Task<ActionResult<UserPermissionDto>> Update(int id, UpdateUserPermissionDto updateUserPermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _userPermissionService.GetByIdAsync(id);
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

                await _userPermissionService.UpdateAsync(updateUserPermissionDto, clientIdClaim);

                await _cache.RemoveAsync($"userPermission_{id}");
                await _cache.RemoveAsync("userPermission");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/userpermission/{id}")]
        public async Task<ActionResult<UserPermissionDto>> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }

                var user = await _userPermissionService.GetByIdAsync(id);

                if (user == null)
                {
                    return NotFound();
                }
                await _userPermissionService.DeleteAsync(id);

                await _cache.RemoveAsync($"userPermission_{id}");
                await _cache.RemoveAsync("userPermission");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/userpermission")]
        public async Task<ActionResult<UserPermissionDto>> Getall()
        {
            try
            {
                var cachedUserPermissions = await _cache.GetStringAsync("userPermission");

                if (!string.IsNullOrEmpty(cachedUserPermissions))
                {
                    var userPermission = JsonConvert.DeserializeObject<List<UserPermissionDto>>(cachedUserPermissions);
                    return Ok(userPermission);
                }

                var user = await _userPermissionService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializeduserPermissions = JsonConvert.SerializeObject(user);
                    await _cache.SetStringAsync("userPermission", serializeduserPermissions, new DistributedCacheEntryOptions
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
        [HttpDelete("bulk/delete/userpermission/{userId}")]
        public async Task<IActionResult> DeleteAllPermissionByRoleId(int userId)
        {
            var result = await _userPermissionService.DeleteByUserIdAsync(userId);

            if (!result)
            {
                return NotFound($"No permissions found for RoleId: {userId}");
            }

            return Ok($"All permissions for RoleId: {userId} have been deleted.");
        }
    }
}

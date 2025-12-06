using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Dto.UserMenuPermission;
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
    public class UserMenuPermissionController : ControllerBase
    {
        private readonly IUserMenuPermissionService _userMenuPermissionService;
        private readonly IDistributedCache _cache;

        public UserMenuPermissionController(IUserMenuPermissionService userMenuPermissionService, IDistributedCache cache)
        {
            _userMenuPermissionService = userMenuPermissionService;
            _cache = cache;
        }
        [Authorize]
        [HttpPost("create/userMenu")]
        public async Task<ActionResult<UserMenuPermissionDto>> Create([FromBody] CreateUserMenuPermissionDto createUserMenuPermissionDto)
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
                var userMenu = await _userMenuPermissionService.CreateAsync(createUserMenuPermissionDto, clientIdClaim);

                await _cache.RemoveAsync("userMenu");

                return Ok(userMenu);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/userMenu")]
        public async Task<ActionResult<UserMenuPermissionDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"userMenu_{id}";

                var cacheduserMenu = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cacheduserMenu))
                {
                    var userMenus = JsonConvert.DeserializeObject<UserMenuPermissionDto>(cacheduserMenu);
                    return Ok(userMenus);
                }

                var userMenu = await _userMenuPermissionService.GetByIdAsync(id);
                if (userMenu == null)
                {
                    return NotFound();
                }

                var serializedRole = JsonConvert.SerializeObject(userMenu);
                await _cache.SetStringAsync(cacheKey, serializedRole, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                return Ok(userMenu);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("edit/userMenu")]
        public async Task<ActionResult<UserMenuPermissionDto>> Update(int userMenuPermissionId, UpdateUserMenuPermissionDto updateUserMenuPermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var userMenu = await _userMenuPermissionService.GetByIdAsync(userMenuPermissionId);
                if (userMenu == null)
                {
                    return NotFound();
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                await _userMenuPermissionService.UpdateAsync(updateUserMenuPermissionDto, clientIdClaim);

                await _cache.RemoveAsync($"userMenu_{userMenuPermissionId}");
                await _cache.RemoveAsync("userMenu");

                return Ok(userMenu);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/userMenu/{userMenuPermissionId}")]
        public async Task<ActionResult<UserMenuPermissionDto>> Delete(int userMenuPermissionId)
        {
            try
            {
                if (userMenuPermissionId == null)
                {
                    return BadRequest();
                }

                var userMenu = await _userMenuPermissionService.GetByIdAsync(userMenuPermissionId);

                if (userMenu == null)
                {
                    return NotFound();
                }
                await _userMenuPermissionService.DeleteAsync(userMenuPermissionId);

                await _cache.RemoveAsync($"userMenu_{userMenuPermissionId}");
                await _cache.RemoveAsync("userMenu");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/userMenu")]
        public async Task<ActionResult<UserMenuPermissionDto>> Getall()
        {
            try
            {
                var cacheduserMenu = await _cache.GetStringAsync("userMenu");

                if (!string.IsNullOrEmpty(cacheduserMenu))
                {
                    var userMenus = JsonConvert.DeserializeObject<List<UserMenuPermissionDto>>(cacheduserMenu);
                    return Ok(userMenus);
                }

                var userMenu = await _userMenuPermissionService.GetAllAsync();
                if (userMenu == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializeduserMenu = JsonConvert.SerializeObject(userMenu);
                    await _cache.SetStringAsync("userMenu", serializeduserMenu, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });

                    return Ok(userMenu);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}

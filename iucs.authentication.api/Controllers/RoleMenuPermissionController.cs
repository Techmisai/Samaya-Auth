using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Dto.RoleMenuPermission;
using iucs.authentication.application.Dto.RolePermission;
using iucs.authentication.application.Service;
using iucs.authentication.domain.Entity.Masters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace iucs.authentication.api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleMenuPermissionController : ControllerBase
    {
        private readonly IRoleMenuPermissionService _roleMenuPermissionService;
        private readonly IDistributedCache _cache;

        public RoleMenuPermissionController(IRoleMenuPermissionService roleMenuPermissionService, IDistributedCache cache)
        {
            _roleMenuPermissionService = roleMenuPermissionService;
            _cache = cache;
        }
        [Authorize]
        [HttpPost("create/roleMenu")]
        public async Task<ActionResult<RoleMenuPermissionDto>> Create([FromBody] List<CreateRoleMenuPermissionDto> createRoleMenuPermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                //var roleMenu = await _roleMenuPermissionService.CreateAsync(createRoleMenuPermissionDto);
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                var tasks = createRoleMenuPermissionDto
                    .Where(dto => dto != null)
                    .Select(dto => _roleMenuPermissionService.CreateAsync(dto, clientIdClaim))
                    .ToList();

                var createdMenus = await Task.WhenAll(tasks);

                await _cache.RemoveAsync("roleMenu");

                return Ok(createdMenus.ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/roleMenu")]
        public async Task<ActionResult<RoleMenuPermissionDto>> GetyById(int roleMenuid)
        {
            try
            {
                var cacheKey = $"roleMenu_{roleMenuid}";

                var cachedroleMenu = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedroleMenu))
                {
                    var roleMenus = JsonConvert.DeserializeObject<RoleMenuPermissionDto>(cachedroleMenu);
                    return Ok(roleMenus);
                }

                var roleMenu = await _roleMenuPermissionService.GetByIdAsync(roleMenuid);
                if (roleMenu == null)
                {
                    return NotFound();
                }

                var serializedRole = JsonConvert.SerializeObject(roleMenu);
                await _cache.SetStringAsync(cacheKey, serializedRole, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                return Ok(roleMenu);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("edit/roleMenu")]
        public async Task<ActionResult<RoleMenuPermissionDto>> Update(int roleMenuid, UpdateRoleMenuPermissionDto updateRoleMenuPermissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var roleMenu = await _roleMenuPermissionService.GetByIdAsync(roleMenuid);
                if (roleMenu == null)
                {
                    return NotFound();
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                await _roleMenuPermissionService.UpdateAsync(updateRoleMenuPermissionDto, clientIdClaim);

                await _cache.RemoveAsync($"roleMenu_{roleMenuid}");
                await _cache.RemoveAsync("roleMenu");

                return Ok(roleMenu);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/roleMenu/{roleMenuid}")]
        public async Task<ActionResult<RoleMenuPermissionDto>> Delete(int roleMenuid)
        {
            try
            {
                if (roleMenuid == null)
                {
                    return BadRequest();
                }

                var roleMenu = await _roleMenuPermissionService.GetByIdAsync(roleMenuid);

                if (roleMenu == null)
                {
                    return NotFound();
                }
                await _roleMenuPermissionService.DeleteAsync(roleMenuid);

                await _cache.RemoveAsync($"roleMenu_{roleMenuid}");
                await _cache.RemoveAsync("roleMenu");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/roleMenu")]
        public async Task<ActionResult<RoleMenuPermissionDto>> Getall()
        {
            try
            {
                var cachedroleMenu = await _cache.GetStringAsync("roleMenu");

                if (!string.IsNullOrEmpty(cachedroleMenu))
                {
                    var roleMenus = JsonConvert.DeserializeObject<List<RoleMenuPermissionDto>>(cachedroleMenu);
                    return Ok(roleMenus);
                }

                var roleMenu = await _roleMenuPermissionService.GetAllAsync();
                if (roleMenu == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedroleMenu = JsonConvert.SerializeObject(roleMenu);
                    await _cache.SetStringAsync("roleMenu", serializedroleMenu, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });

                    return Ok(roleMenu);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("bulk/delete/rolemenu/{roleId}")]
        public async Task<IActionResult> DeleteAllPermissionByRoleId(int roleId)
        {
            var result = await _roleMenuPermissionService.DeleteByRoleIdAsync(roleId);

            if (!result)
            {
                return NotFound($"No menus found for RoleId: {roleId}");
            }

            return Ok($"All menus for RoleId: {roleId} have been deleted.");
        }
    }
}

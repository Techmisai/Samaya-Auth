using iucs.authentication.application.Dto.Permission;
using iucs.authentication.application.Dto.RoleModulePermission;
using iucs.authentication.application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace iucs.authentication.api.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleModuleController : ControllerBase
    {
        private readonly IRoleModuleService _roleModuleService;
        private readonly IDistributedCache _cache;

        public RoleModuleController(IRoleModuleService roleModuleService, IDistributedCache cache)
        {
            _roleModuleService = roleModuleService;
            _cache = cache;
        }
        //[HttpPost("create/roleModule")]
        //public async Task<ActionResult<RoleModuleDto>> Create([FromBody] CreateRoleModuleDto createRoleModuleDto)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest("One or More Field Required");
        //        }
        //        var roleModule = await _roleModuleService.CreateAsync(createRoleModuleDto);

        //        await _cache.RemoveAsync("roleModule");

        //        return Ok(roleModule);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}
        //[HttpPost("create/roleModules")]
        //public async Task<ActionResult<List<RoleModuleDto>>> Create([FromBody] List<CreateRoleModuleDto> createRoleModuleDtos)
        //{
        //    try
        //    {
        //        if (createRoleModuleDtos == null || !createRoleModuleDtos.Any())
        //        {
        //            return BadRequest("At least one role module is required.");
        //        }

        //        var createdRoleModules = new List<RoleModuleDto>();

        //        foreach (var dto in createRoleModuleDtos)
        //        {
        //            if (dto == null)
        //                continue;

        //            var result = await _roleModuleService.CreateAsync(dto);
        //            createdRoleModules.Add(result);
        //        }

        //        await _cache.RemoveAsync("roleModule");

        //        return Ok(createdRoleModules);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}
        [Authorize]
        [HttpPost("create/roleModules")]
        public async Task<ActionResult<List<RoleModuleDto>>> Create([FromBody] List<CreateRoleModuleDto> createRoleModuleDtos)
        {
            try
            {
                if (createRoleModuleDtos == null || !createRoleModuleDtos.Any())
                {
                    return BadRequest("At least one role module is required.");
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                var tasks = createRoleModuleDtos
                    .Where(dto => dto != null)
                    .Select(dto => _roleModuleService.CreateAsync(dto, clientIdClaim))
                    .ToList();

                var createdModules = await Task.WhenAll(tasks);

                await _cache.RemoveAsync("roleModule");

                return Ok(createdModules.ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/roleModule")]
        public async Task<ActionResult<RoleModuleDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"roleModule_{id}";

                var cachedRoleModule = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedRoleModule))
                {
                    var roleModules = JsonConvert.DeserializeObject<RoleModuleDto>(cachedRoleModule);
                    return Ok(roleModules);
                }

                var roleModule = await _roleModuleService.GetByIdAsync(id);
                if (roleModule == null)
                {
                    return NotFound();
                }

                var serializedroleModule = JsonConvert.SerializeObject(roleModule);
                await _cache.SetStringAsync(cacheKey, serializedroleModule, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                return Ok(roleModule);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("edit/roleModule")]
        public async Task<ActionResult<RoleModuleDto>> Update(int roleModuleid, UpdateRoleModuleDto updateRoleModuleDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var roleModule = await _roleModuleService.GetByIdAsync(roleModuleid);
                if (roleModule == null)
                {
                    return NotFound();
                }
                var clientIdClaim = User.FindFirst("ClientId")?.Value;
                if (string.IsNullOrEmpty(clientIdClaim))
                {
                    return Unauthorized("ClientId claim is missing");
                }
                var clientId = Guid.Parse(clientIdClaim);
                await _roleModuleService.UpdateAsync(updateRoleModuleDto, clientIdClaim);

                await _cache.RemoveAsync($"roleModule_{roleModuleid}");
                await _cache.RemoveAsync("roleModule");

                return Ok(roleModule);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/roleModule/{id}")]
        public async Task<ActionResult<RoleModuleDto>> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }

                var roleModule = await _roleModuleService.GetByIdAsync(id);

                if (roleModule == null)
                {
                    return NotFound();
                }
                await _roleModuleService.DeleteAsync(id);

                await _cache.RemoveAsync($"roleModule_{id}");
                await _cache.RemoveAsync("roleModule");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/roleModule")]
        public async Task<ActionResult<RoleModuleDto>> Getall()
        {
            try
            {
                var cachedRoleModule = await _cache.GetStringAsync("roleModule");

                if (!string.IsNullOrEmpty(cachedRoleModule))
                {
                    var biometricDevices = JsonConvert.DeserializeObject<List<RoleModuleDto>>(cachedRoleModule);
                    return Ok(biometricDevices);
                }

                var roleModule = await _roleModuleService.GetAllAsync();
                if (roleModule == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedroleModules = JsonConvert.SerializeObject(roleModule);
                    await _cache.SetStringAsync("roleModule", serializedroleModules, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });

                    return Ok(roleModule);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("bulk/delete/rolepermission/{roleId}")]
        public async Task<IActionResult> DeleteAllPermissionByRoleId(int roleId)
        {
            var result = await _roleModuleService.DeleteByRoleIdAsync(roleId);

            if (!result)
            {
                return NotFound($"No permissions found for RoleId: {roleId}");
            }

            return Ok($"All permissions for RoleId: {roleId} have been deleted.");
        }
    }
}

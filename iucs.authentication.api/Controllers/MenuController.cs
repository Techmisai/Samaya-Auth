using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.Role;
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
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;
        private readonly IDistributedCache _cache;

        public MenuController(IMenuService menuService, IDistributedCache cache)
        {
            _menuService = menuService;
            _cache = cache;
        }
        [HttpPost("create/menu")]
        public async Task<ActionResult<MenuDto>> Create([FromBody] CreateMenuDto createMenuDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                var user = await _menuService.CreateAsync(createMenuDto);

                await _cache.RemoveAsync("menu");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/menu")]
        public async Task<ActionResult<MenuDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"menu_{id}";

                var cachedMenu = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedMenu))
                {
                    var role = JsonConvert.DeserializeObject<MenuDto>(cachedMenu);
                    return Ok(role);
                }

                var menu = await _menuService.GetByIdAsync(id);
                if (menu == null)
                {
                    return NotFound();
                }

                var serializedRole = JsonConvert.SerializeObject(menu);
                await _cache.SetStringAsync(cacheKey, serializedRole, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                return Ok(menu);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut("edit/menu")]
        public async Task<ActionResult<MenuDto>> Update(int menuId, UpdateMenuDto updateMenuDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _menuService.GetByIdAsync(menuId);
                if (user == null)
                {
                    return NotFound();
                }
                await _menuService.UpdateAsync(updateMenuDto);

                await _cache.RemoveAsync($"menu_{menuId}");
                await _cache.RemoveAsync("menu");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/menu/{menuId}")]
        public async Task<ActionResult<MenuDto>> Delete(int menuId)
        {
            try
            {
                if (menuId == null)
                {
                    return BadRequest();
                }

                var user = await _menuService.GetByIdAsync(menuId);

                if (user == null)
                {
                    return NotFound();
                }
                await _menuService.DeleteAsync(menuId);

                await _cache.RemoveAsync($"menu_{menuId}");
                await _cache.RemoveAsync("menu");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/menu")]
        public async Task<ActionResult<MenuDto>> Getall()
        {
            try
            {
                var cachedRole = await _cache.GetStringAsync("menu");

                if (!string.IsNullOrEmpty(cachedRole))
                {
                    var roles = JsonConvert.DeserializeObject<List<MenuDto>>(cachedRole);
                    return Ok(roles);
                }

                var menu = await _menuService.GetAllAsync();
                if (menu == null)
                {
                    return NotFound();
                }
                else
                {
                    var serializedRoles = JsonConvert.SerializeObject(menu);
                    await _cache.SetStringAsync("menu", serializedRoles, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });

                    return Ok(menu);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}

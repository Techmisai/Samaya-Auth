using iucs.authentication.application.Dto.Configration;
using iucs.authentication.application.Dto.Module;
using iucs.authentication.application.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace iucs.authentication.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigrationController : ControllerBase
    {
        private readonly IConfigrationService _configrationService;
        private readonly IDistributedCache _cache;

        public ConfigrationController(IConfigrationService configrationService, IDistributedCache cache)
        {
            _configrationService = configrationService;
            _cache = cache;
        }
        [HttpPost("create/configration")]
        public async Task<ActionResult<ConfigrationDto>> Create([FromBody] CreateConfigrationDto createConfigrationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                var configration = await _configrationService.CreateAsync(createConfigrationDto);

                await _cache.RemoveAsync("configration");

                return Ok(configration);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("getbyid/configration/{id}")]
        public async Task<ActionResult<ConfigrationDto>> GetyById(int id)
        {
            try
            {
                var cacheKey = $"configration_{id}";

                var cachedConfigration = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedConfigration))
                {
                    var configrations = JsonConvert.DeserializeObject<ConfigrationDto>(cachedConfigration);
                    return Ok(configrations);
                }

                var configration = await _configrationService.GetByIdAsync(id);
                if (configration == null)
                {
                    return NotFound();
                }
                var serializedconfigration = JsonConvert.SerializeObject(configration);
                await _cache.SetStringAsync(cacheKey, serializedconfigration, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

                return Ok(configration);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut("edit/configration")]
        public async Task<ActionResult<ConfigrationDto>> Update(int id, UpdateConfigrationDto updateConfigrationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingConfig = await _configrationService.GetByIdAsync(id);
                if (existingConfig == null)
                {
                    return NotFound($"Configration with ID {id} not found.");
                }

                existingConfig.PrimaryColor = updateConfigrationDto.PrimaryColor;
                existingConfig.SecondaryColor = updateConfigrationDto.SecondaryColor;
                existingConfig.BackGround = updateConfigrationDto.BackGround;
                existingConfig.BodyBackGround = updateConfigrationDto.BodyBackGround;
                existingConfig.AButton = updateConfigrationDto.AButton;
                existingConfig.SelectedColor = updateConfigrationDto.SelectedColor;
                existingConfig.Button = updateConfigrationDto.Button;
                existingConfig.Elevated = updateConfigrationDto.Elevated;
                existingConfig.CheckIn = updateConfigrationDto.CheckIn;
                existingConfig.Check = updateConfigrationDto.Check;
                existingConfig.CheckOut = updateConfigrationDto.CheckOut;
                existingConfig.Action = updateConfigrationDto.Action;
                existingConfig.AppName = updateConfigrationDto.AppName;
                existingConfig.LogoUrl = updateConfigrationDto.LogoUrl;
                existingConfig.ClientId = updateConfigrationDto.ClientId;

                await _configrationService.UpdateAsync(existingConfig);

                await _cache.RemoveAsync($"configration_{id}");
                await _cache.RemoveAsync("configration");

                return Ok(existingConfig);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("delete/configration/{userid}")]
        public async Task<ActionResult<ConfigrationDto>> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }

                var configration = await _configrationService.GetByIdAsync(id);

                if (configration == null)
                {
                    return NotFound();
                }
                await _configrationService.DeleteAsync(id);

                await _cache.RemoveAsync($"configration_{id}");
                await _cache.RemoveAsync("configration");

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("getalldata/configration")]
        public async Task<ActionResult<ConfigrationDto>> Getall()
        {
            try
            {
                var configration = await _configrationService.GetAllAsync();
                if (configration == null)
                {
                    return NotFound();
                }
                return Ok(configration);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}

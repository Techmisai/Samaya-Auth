using iucs.authentication.application.Dto.Configration;
using iucs.authentication.application.Dto.User;
using iucs.authentication.application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace iucs.authentication.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IApplicationService _applicationService;
        public AuthController(IAuthService authService, IApplicationService applicationService)
        {
            _authService = authService;
            _applicationService = applicationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginRequest)
        {
            var response = await _authService.AuthenticateUserAsync(loginRequest);

            if (response == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(response);
        }
        [Authorize]
        [HttpPost("create/users")]
        public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                //var exisitingUser = await _authService.GetByEmailAsync(createUserDto.Email);
                //if (exisitingUser != null)
                //{
                //    return Conflict("Email/Username Already Exists");
                //}
                if (!ModelState.IsValid)
                {
                    return BadRequest("One or More Field Required");
                }
                var clientIdClaim =
                    User.FindFirst("ClientId")?.Value ??
                    User.FindFirst("clientid")?.Value;

                if (string.IsNullOrEmpty(clientIdClaim))
                    return Unauthorized("ClientId claim is missing");

                if (!int.TryParse(clientIdClaim, out var clientId))
                    return BadRequest("Invalid ClientId format. Expected numeric value.");

                var user = await _authService.CreateAsync(createUserDto, clientIdClaim);
                return Ok(user);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpGet]
        [Route("getbyid/role")]
        public async Task<ActionResult<UserDto>> GetyById(int id)
        {
            try
            {
                var user = await _authService.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpPut("edit/users")]
        public async Task<ActionResult<UserDto>> Update(int userid, UpdateUserDto updateUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest();
                }
                var user = await _authService.GetByIdAsync(userid);
                if (user == null)
                {
                    return NotFound();
                }
                await _authService.UpdateAsync(updateUserDto);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("delete/users/{id}")]
        public async Task<ActionResult<UserDto>> Delete(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }

                var user = await _authService.GetByIdAsync(id);

                if (user == null)
                {
                    return NotFound();
                }
                await _authService.DeleteAsync(id);

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [Authorize]
        [HttpGet("getalldata/users")]
        public async Task<ActionResult<UserDto>> Getall()
        {
            try
            {
                var user = await _authService.GetAllAsync();
                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                   return Ok(user);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        //[Authorize]
        [HttpPut("update/password")]
        public async Task<IActionResult> UpdatePasswordByEmpCode([FromQuery] string empCode, [FromQuery] string newPassword)
        {
            try
            {
                await _authService.UpdatePasswordAsync(empCode, newPassword);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"Password update failed: {ex.Message}");
            }
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        {
            var result = await _authService.RefreshTokenAsync(model.AccessToken, model.RefreshToken);
            if (result == null)
                return Unauthorized("Invalid or expired refresh token.");

            return Ok(result);
        }
        [HttpGet("menu/{empCode}/{selectedProjects}")]
        public async Task<IActionResult> GetMenuByUser(string empCode, string selectedProjects)
        {
            try
            {
                var project = await _applicationService.GetIdByName(selectedProjects);
                var user = await _authService.GetDataByEmpCodeAsync(empCode);
                if(project == null)
                {
                    return NotFound();
                }
                var menus = await _authService.GetMenusForDashboard(user.RoleId, project.ProjectId);
                return Ok(menus);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

    }
}

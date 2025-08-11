using FirstAllyBanking.Core.DTOModels.Commands;
using FirstAllyBanking.Core.Helpers;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstAllyBanking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ProflieController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUsersService _usersService;
        public ProflieController(IAuthService authService, IUsersService usersService)
        {
            _authService = authService;
            _usersService = usersService;
        }
        [AllowAnonymous]
        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequestCommand loginCommand)
        {
            if (loginCommand == null)
            {
                return BadRequest("Login data is required.");
            }
            try
            {
                var result = await _authService.AuthenticateUser(loginCommand.Username, loginCommand.Password);
                if (result == null)
                {
                    return Unauthorized("Invalid username or password.");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [AllowAnonymous]
        [HttpPost("AddUser")]
        public async Task<IActionResult> AddUser([FromBody] RegisterUser userCommand)
        {
            if (userCommand == null)
            {
                return BadRequest("User data is required.");
            }
            try
            {
                var result = await _usersService.RegisterUser(userCommand);
                if (result == null)
                {
                    return BadRequest("Failed to add user.");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }

        }

        [HttpPost("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] RegisterUser userCommand)
        {
            if (userCommand == null)
            {
                return BadRequest("User data is required.");
            }
            try
            {
                var result = await _usersService.UpdateUser(userCommand);
                if (result == null)
                {
                    return BadRequest("Failed to update user.");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
    }
}

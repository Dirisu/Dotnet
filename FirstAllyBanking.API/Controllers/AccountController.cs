using FirstAllyBanking.Core.DTOModels.RequestDto;
using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Infrastructure.Services.Implementation;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstAllyBanking.API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountCreationService _accountCreationService;

        public AccountController(IAccountCreationService accountCreationService)
        {
            _accountCreationService = accountCreationService;
        }

        [HttpPost("CreateAccount")]
        public async Task<IActionResult> CreateAccount([FromBody] AccountCreationRequestDto customerInfo)
        {
            var result = await _accountCreationService.CreateAccountAsync(customerInfo);

            if(result.StatusCode == 200)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result.Message);
            }
        }
    }
}

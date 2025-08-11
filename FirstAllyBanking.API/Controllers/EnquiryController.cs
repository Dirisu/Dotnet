using FirstAllyBanking.Core.Repositories.Implementation;
using FirstAllyBanking.Core.Repositories.Interface;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstAllyBanking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnquiryController : ControllerBase
    {
        private readonly IAccountRepo _accountRepo;
        private readonly IRedisCacheService _cache;

        public EnquiryController(IAccountRepo accountRepo, IRedisCacheService cache)
        {
            _accountRepo = accountRepo;
            _cache = cache;
        }

        [HttpGet("GetAccountDetails/{accountNo}")]
        public async Task<IActionResult> GetAccountDetails(string accountNo)
        {
            if (string.IsNullOrEmpty(accountNo))
            {
                return BadRequest("Account number cannot be null or empty.");
            }
            try
            {
                var accountCache = await _cache.GetData<dynamic>(accountNo);
                if (accountCache != null)
                {
                    return Ok(accountCache);
                }
                var accountDetails = await _accountRepo.GetAccountDetails(accountNo);
                _cache.SetData(accountNo, accountDetails);
                //if (accountDetails == null)
                //{
                //    return NotFound($"No account found with account number: {accountNo}");
                //}
                return Ok(accountDetails);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpGet("GetTransactionHistory/{accountNo}")]
        public async Task<IActionResult> GetTransactionDetails(string accountNo)
        {
            if (string.IsNullOrEmpty(accountNo))
            {
                return BadRequest("Account number cannot be null or empty.");
            }
            try
            {
                var accountDetails = await _accountRepo.GetTransactionHistory(accountNo);

                if (accountDetails == null)
                {
                    return NotFound($"No transaction record found with account number: {accountNo}");
                }
                return Ok(accountDetails);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
    }
}

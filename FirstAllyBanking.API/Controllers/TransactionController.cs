using FirstAllyBanking.Infrastructure.Commands;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace FirstAllyBanking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : Controller
    {
        private readonly ITransactionService _transactionService;
        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("Transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransactionCommand transaction)
        {
            if (transaction == null)
            {
                return BadRequest("Transaction data is required.");
            }
            try
            {
                var result = await _transactionService.DoTransfer(transaction);
                return Ok(result);
            }catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
        [HttpPost("Deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositCommand deposit)
        {
            if (deposit == null)
            {
                return BadRequest("Deposit data is required.");
            }
            try
            {
                var result = await _transactionService.DoDeposit(deposit);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
        [HttpPost("Withdrawal")]
        public async Task<IActionResult> Withdrawal([FromBody] WithdrawalCommand transaction)
        {
            if (transaction == null)
            {
                return BadRequest("Withdrawal data is required.");
            }
            try
            {
                var result = await _transactionService.DoWithdrawal(transaction);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
    }
}

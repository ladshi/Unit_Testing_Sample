using HiddenChargesAnalyzer.Services;
using Microsoft.AspNetCore.Mvc;
using HiddenChargesAnalyzer.Models;

namespace HiddenChargesAnalyzer.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _txService;
        public TransactionsController(ITransactionService txService) => _txService = txService;

        [HttpPost] public IActionResult Add(Transaction tx) { _txService.AddTransaction(tx); return Ok(); }
        [HttpGet("{userId}")]
        public IActionResult GetHiddenCharges(int userId)
            => Ok(_txService.CalculateTotalHiddenCharges(userId));
    }
}

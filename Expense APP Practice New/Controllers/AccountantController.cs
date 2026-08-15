using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Expense_APP_Practice_New.Data;
using Expense_APP_Practice_New.Services;
using Expense_APP_Practice_New.Models;



namespace Expense_APP_Practice_New.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountantController : ControllerBase
    {
        private readonly AccountantService _accountantService;

        public AccountantController(AccountantService accountantService) { 
        
            _accountantService = accountantService;
        }

        [HttpGet("get-approved-expenses")]
        public IActionResult GetApprovedExpenses()
        {
            var approvedExpenses = _accountantService.GetApprovedExpenses();
            return Ok(approvedExpenses);
        }

        [HttpPut("expenses/{expenseId}/accountant-pay")]
        public IActionResult PayExpense(int expenseId)
        {
            _accountantService.PayExpense(expenseId);
            return Ok();
        }
    }
}

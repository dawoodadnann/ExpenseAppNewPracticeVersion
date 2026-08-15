using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Expense_APP_Practice_New.Data;
using Expense_APP_Practice_New.Services;
using Expense_APP_Practice_New.Models;

namespace Expense_APP_Practice_New.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManagerController : ControllerBase
    {
        private readonly ManagerService _managerService;

        public ManagerController(ManagerService s)
        {
            _managerService = s;
        }

        [HttpGet("get-expenses-by-manager")]
        public IActionResult GetExpensesByManager(int managerId)
        {
            var managerExpenses = _managerService.GetExpensesByManager(managerId);
            return Ok(managerExpenses);
        }

        [HttpPut("expenses/{expenseId}/approve")]
        public IActionResult ApproveExpense( int expenseId, [FromQuery] int managerId)
        {
            try
            {
                _managerService.ApproveExpense(managerId, expenseId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPut("expenses/{expenseId}/reject")]
        public IActionResult RejectExpense(int expenseId, [FromQuery] int managerId)
        {
            try
            {
                _managerService.RejectExpense(managerId, expenseId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Expense_APP_Practice_New.Data;
using Expense_APP_Practice_New.Services;
using Expense_APP_Practice_New.Models;



namespace Expense_APP_Practice_New.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly ExpenseService _expenseService;

        public ExpenseController(ExpenseService expenseService)
        {
            _expenseService = expenseService;
        }
        //[HttpGet("get-all-books")]
        //public IActionResult GetAllBooks()
        //{
        //    var allBooks = _booksService.GetAllBooks();
        //    return Ok(allBooks);
        //}

        [HttpGet("get-all-expenses")]
        public IActionResult GetAllExpenses()
        {
            var allExpenses = _expenseService.GetExpenses();
            return Ok(allExpenses);
        }

        [HttpGet("get-expense-by-id/{id}")]
        public IActionResult GetExpensesById(int id)
        {
            var expense = _expenseService.GetExpenseById(id);
            return Ok(expense);
        }

        [HttpPost("add-expense")]
        public IActionResult AddExpense(Expense expense)
        {
            _expenseService.AddExpense(expense);
            return Ok();
        }

        [HttpPut("update-expense")]
        public IActionResult UpdateExpense(Expense expense)
        {
            _expenseService.UpdateExpense(expense);
            return Ok();
        }

        [HttpDelete("delete-expense/{id}")]
        public IActionResult DeleteExpense(int id)
        {
            _expenseService.DeleteExpense(id);
            return Ok();
        }

        [HttpGet("get-expenses-by-emp")]
        public IActionResult GetExpensebyEmp(int empId)
        {
            var expenses = _expenseService.GetExpenseByEmployee(empId);
            return Ok(expenses);
        }
    }
}

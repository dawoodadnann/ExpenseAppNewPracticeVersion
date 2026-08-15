using Expense_APP_Practice_New.Data;

namespace Expense_APP_Practice_New.Services
{
    public class ExpenseService
    {
        private readonly AppDbContext _context;
        public ExpenseService(AppDbContext context)
        {
            _context = context;
        }

        public void AddExpense(Models.Expense expense)
        {
            _context.Expenses.Add(expense);
            _context.SaveChanges();
        }

        public List<Models.Expense> GetExpenses()
        {
            return _context.Expenses.ToList();
        }

        public Models.Expense GetExpenseById(int id)
        {
            return _context.Expenses.First(x => x.Id == id);
        }

        public void UpdateExpense(Models.Expense expense)
        {
            _context.Expenses.Update(expense);
            _context.SaveChanges();
        }

        public void DeleteExpense(int id)
        {
            var expense = _context.Expenses.First(x => x.Id == id);
            _context.Expenses.Remove(expense);
            _context.SaveChanges();
        }

        //public List<Models.Expense> GetExpensesByEmployeeId(int employeeId)
        //{
        //    return _context.Expenses.Where(x => x.EmployeeId == employeeId).ToList();
        //}

        public List<Models.Expense> GetExpenseByEmployee(int empId)
        {
            var x = _context.Expenses.Where(x => x.EmployeeId == empId).ToList();

            return x;
        }


    }
}

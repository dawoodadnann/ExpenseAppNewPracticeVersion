using Expense_APP_Practice_New.Data;
using Expense_APP_Practice_New.Models;
using Expense_APP_Practice_New.Models.Enums;

namespace Expense_APP_Practice_New.Services
{
    public class ManagerService
    {
        private readonly AppDbContext _context;
        public ManagerService(AppDbContext context)
        {
            _context = context;
        }
        public List<Models.Employee> GetDirectReports(int managerId)
        {
            return _context.Employees.Where(e => e.ManagerId == managerId).ToList();
        }

        public List<Models.Expense> GetExpensesByManager (int managerId)
        {
            // Models.Employee manager = _context.Employees.First(x => x.Id == managerId);
            //List<Models.Employee> team = GetDirectReports(managerId);

            //var expenses = new List<Models.Expense>();

            //foreach (var employee in team)
            //{
            //    var employeeExpenses = _context.Expenses.Where(x => x.EmployeeId == employee.Id).ToList();
            //    expenses.AddRange(employeeExpenses);
            //}


            //Above is my (Dawood's) solution which was right but had N+1 Query problem. Below is the solution that uses a single query to get all expenses for employees managed by the given manager.
            var expenses = _context.Expenses
        .Where(expense =>
            _context.Employees.Any(employee =>
                employee.Id == expense.EmployeeId &&
                employee.ManagerId == managerId))
        .ToList();

            return expenses;
        }

        public void ApproveExpense(int managerId, int expenseId)
        {
            // 1. Find expense
            var expense = _context.Expenses
                .FirstOrDefault(x => x.Id == expenseId);

            if (expense == null)
            {
                throw new KeyNotFoundException("Expense not found.");
            }

            // 2. Find employee who owns the expense
            var employee = _context.Employees
                .FirstOrDefault(x => x.Id == expense.EmployeeId);

            if (employee == null)
            {
                throw new InvalidOperationException(
                    "The employee associated with this expense does not exist.");
            }

            // 3. Make sure employee actually has a manager
            if (employee.ManagerId == null)
            {
                throw new InvalidOperationException(
                    "This employee does not have a manager.");
            }

            // 4. Make sure this manager manages the employee
            if (employee.ManagerId != managerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to approve this expense.");
            }

            // 5. Expense must currently be pending
            if (expense.Status != ExpenseStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending expenses can be approved.");
            }

            // 6. Approve
            expense.Status = ExpenseStatus.Approved;

            // 7. Save
            _context.SaveChanges();
        }


        public void RejectExpense(int managerId, int expenseId)
        {
            var expense = _context.Expenses
                .FirstOrDefault(x => x.Id == expenseId);

            if (expense == null)
            {
                throw new KeyNotFoundException("Expense not found.");
            }

            var employee = _context.Employees
                .FirstOrDefault(x => x.Id == expense.EmployeeId);

            if (employee == null)
            {
                throw new InvalidOperationException(
                    "The employee associated with this expense does not exist.");
            }

            if (employee.ManagerId == null)
            {
                throw new InvalidOperationException(
                    "This employee does not have a manager.");
            }

            if (employee.ManagerId != managerId)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to reject this expense.");
            }

            if (expense.Status != ExpenseStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending expenses can be rejected.");
            }

            expense.Status = ExpenseStatus.Rejected;

            _context.SaveChanges();
        }
    }
}

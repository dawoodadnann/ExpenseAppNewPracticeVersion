using Expense_APP_Practice_New.Models;
using Expense_APP_Practice_New.Models.Enums;
using Expense_APP_Practice_New.Data;

namespace Expense_APP_Practice_New.Services

{
    public class AccountantService
    {

        private readonly AppDbContext _context;
        public AccountantService(AppDbContext c)
        {
            _context = c;

        }


        public List<Models.Expense> GetApprovedExpenses()
        {
            var allExpenses = _context.Expenses.ToList();
            var ApprovedExpenses = new List<Models.Expense>();
            foreach (var expense in allExpenses)
            {
                if (expense.Status == ExpenseStatus.Approved)
                {
                    ApprovedExpenses.Add(expense);
                }
            }
            return ApprovedExpenses;

        }

        public void PayExpense(int ExpenseId)
        {
            var expense = _context.Expenses.FirstOrDefault(x => x.Id == ExpenseId);
            if (expense == null)
            {
                throw new Exception("Expense not found");
            }
            if (expense.Status != ExpenseStatus.Approved)
            {
                throw new Exception("Expense is not approved");
            }
            expense.Status = ExpenseStatus.Paid;
            _context.SaveChanges();


        }
    }
}

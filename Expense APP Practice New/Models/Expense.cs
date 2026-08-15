using Expense_APP_Practice_New.Models.Enums;

namespace Expense_APP_Practice_New.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        
        public int EmployeeId { get; set; }

        public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;

    }
}

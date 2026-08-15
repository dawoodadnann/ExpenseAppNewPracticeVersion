namespace Expense_APP_Practice_New.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string username { get; set; }

        public string password { get; set; }

        //public int managerId { get; set; }

        public string department { get; set; }

        public List<Expense> Expenses { get; set; } = new List<Expense>();

        public int? ManagerId { get; set; }

        // Navigation property pointing to the manager
        public Employee Manager { get; set; }

        // Navigation property pointing to the direct reports
        public ICollection<Employee> DirectReports { get; set; } = new List<Employee>();
    }
}

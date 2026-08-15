using Expense_APP_Practice_New.Data;

namespace Expense_APP_Practice_New.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public void AddEmployee(Models.Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();

        }

        public List<Models.Employee> GetAllEmployees()
        {
            return _context.Employees.ToList();
        }

        public Models.Employee GetEmpById(int id)
        {
           var e = _context.Employees.First(x => x.Id == id);
            return e;
        }

        public void UpdateEmp(Models.Employee e)
        {
            _context.Employees.Update(e);

            _context.SaveChanges();
        }

        public void DeleteEmp(int id)
        {

            var e = _context.Employees.First(x => x.Id == id);
            _context.Employees.Remove(e);

            _context.SaveChanges();
        }


    }
}

using Expense_APP_Practice_New.Models;

namespace Expense_APP_Practice_New.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Don't seed again if employees already exist
            if (context.Employees.Any())
            {
                return;
            }

            // Managers
            var ali = new Employee
            {
                Name = "Ali",
                username = "ali",
                password = "password",
                department = "IT",
                ManagerId = null
            };

            var sara = new Employee
            {
                Name = "Sara",
                username = "sara",
                password = "password",
                department = "Finance",
                ManagerId = null
            };

            context.Employees.AddRange(ali, sara);
            context.SaveChanges();

            // Employees reporting to Ali
            var ahmed = new Employee
            {
                Name = "Ahmed",
                username = "ahmed",
                password = "password",
                department = "IT",
                ManagerId = ali.Id
            };

            var dawood = new Employee
            {
                Name = "Dawood",
                username = "dawood",
                password = "password",
                department = "IT",
                ManagerId = ali.Id
            };

            // Employee reporting to Sara
            var hamza = new Employee
            {
                Name = "Hamza",
                username = "hamza",
                password = "password",
                department = "Finance",
                ManagerId = sara.Id
            };

            context.Employees.AddRange(ahmed, dawood, hamza);
            context.SaveChanges();

            // Expenses
            var expenses = new List<Expense>
            {
                new Expense
                {
                    Title = "Taxi",
                    Description = "Taxi to client meeting",
                    Amount = 1200,
                    Date = DateTime.Now.AddDays(-3),
                    EmployeeId = ahmed.Id
                },

                new Expense
                {
                    Title = "Lunch",
                    Description = "Lunch with client",
                    Amount = 2500,
                    Date = DateTime.Now.AddDays(-2),
                    EmployeeId = ahmed.Id
                },

                new Expense
                {
                    Title = "Internet",
                    Description = "Monthly internet expense",
                    Amount = 3000,
                    Date = DateTime.Now.AddDays(-5),
                    EmployeeId = dawood.Id
                },

                new Expense
                {
                    Title = "Travel",
                    Description = "Travel to Lahore",
                    Amount = 15000,
                    Date = DateTime.Now.AddDays(-7),
                    EmployeeId = hamza.Id
                }
            };

            context.Expenses.AddRange(expenses);
            context.SaveChanges();
        }
    }
}
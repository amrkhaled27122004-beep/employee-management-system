using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                context.Database.EnsureCreated();

                if (context.Departments.Any())
                {
                    return; // تم ملء قاعدة البيانات سابقاً
                }

                var departments = new Department[]
                {
                    new Department { Name = "IT" },
                    new Department { Name = "Human Resources" },
                    new Department { Name = "Finance" },
                    new Department { Name = "Marketing" }
                };
                context.Departments.AddRange(departments);
                context.SaveChanges();

                var jobTitles = new JobTitle[]
                {
                    new JobTitle { Title = "Software Developer" },
                    new JobTitle { Title = "QA Tester" },
                    new JobTitle { Title = "HR Specialist" },
                    new JobTitle { Title = "Accountant" }
                };
                context.JobTitles.AddRange(jobTitles);
                context.SaveChanges();

                var employees = new Employee[]
                {
                    new Employee { FullName = "أحمد محمود", Email = "ahmed@example.com", PhoneNumber = "01012345678", HireDate = DateTime.Now.AddYears(-2), Salary = 12000, DepartmentId = 1, JobTitleId = 1 },
                    new Employee { FullName = "سارة علي", Email = "sara@example.com", PhoneNumber = "01187654321", HireDate = DateTime.Now.AddYears(-1), Salary = 9000, DepartmentId = 2, JobTitleId = 3 }
                };
                context.Employees.AddRange(employees);
                context.SaveChanges();
            }
        }
    }
}
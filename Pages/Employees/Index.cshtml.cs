using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

namespace EmployeeManagement.Pages.Employees
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Employee> Employee { get; set; } = default!;

        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public async Task OnGetAsync(int? pageIndex)
        {
            PageIndex = pageIndex ?? 1;
            int pageSize = 5;

            var employeesQuery = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.JobTitle)
                .AsNoTracking();

            int count = await employeesQuery.CountAsync();
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            Employee = await employeesQuery
                .Skip((PageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
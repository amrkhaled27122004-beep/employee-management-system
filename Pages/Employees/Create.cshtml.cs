using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data;
using EmployeeManagement.Models;

namespace EmployeeManagement.Pages.Employees
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Employee Employee { get; set; } = default!;

        public SelectList DepartmentName { get; set; } = default!;
        public SelectList JobTitleName { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadDropDownsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? Photo)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync();
                return Page();
            }

            if (Photo != null && Photo.Length > 0)
            {
                var folderPath = Path.Combine(_environment.WebRootPath, "images");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Photo.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Photo.CopyToAsync(stream);
                }

                Employee.ProfileImagePath = fileName;
            }

            _context.Employees.Add(Employee);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task LoadDropDownsAsync()
        {
            var departments = await _context.Departments.ToListAsync();
            var jobTitles = await _context.JobTitles.ToListAsync();

            DepartmentName = new SelectList(departments, "Id", "Name");
            JobTitleName = new SelectList(jobTitles, "Id", "Title");
        }
    }
}
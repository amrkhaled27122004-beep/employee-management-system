using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Pages.Employees
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Employee Employee { get; set; } = default!;

        [BindProperty]
        public IFormFile? UploadImage { get; set; }

        [BindProperty]
        public bool DeleteImage { get; set; }

        public SelectList DepartmentList { get; set; } = default!;
        public SelectList JobTitleList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null) return NotFound();

            Employee = employee;
            await LoadDropDownsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync();
                return Page();
            }

            // جلب بيانات الموظف القديمة من قاعدة البيانات للتحقق من الصورة الحالية
            var employeeInDb = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == Employee.Id);
            if (employeeInDb == null) return NotFound();

            string? currentFileName = employeeInDb.ProfileImagePath;

            // 1. إذا اختار المستخدم حذف الصورة الحالية
            if (DeleteImage && !string.IsNullOrEmpty(currentFileName))
            {
                DeleteImageFile(currentFileName);
                Employee.ProfileImagePath = null;
                currentFileName = null; // تفريغ المتغير لمنع حذفه مرتين لو رفع صورة جديدة في نفس المرة
            }
            else
            {
                // الاحتفاظ بالصورة القديمة في حالة عدم حذفها وعدم رفع صورة جديدة
                Employee.ProfileImagePath = currentFileName;
            }

            // 2. إذا تم رفع صورة جديدة
            if (UploadImage != null && UploadImage.Length > 0)
            {
                // حذف الصورة القديمة من السيرفر إن وجد اسم سابق
                if (!string.IsNullOrEmpty(currentFileName))
                {
                    DeleteImageFile(currentFileName);
                }

                // حفظ الصورة الجديدة في مجلد wwwroot/images
                var imagesFolder = Path.Combine(_environment.WebRootPath, "images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(UploadImage.FileName);
                var filePath = Path.Combine(imagesFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await UploadImage.CopyToAsync(stream);
                }

                // تخزين اسم الملف فقط ليتوافق مع Create و Index
                Employee.ProfileImagePath = fileName;
            }

            _context.Attach(Employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(Employee.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }

        private void DeleteImageFile(string fileName)
        {
            var cleanFileName = fileName.TrimStart('/');
            if (cleanFileName.StartsWith("images/"))
            {
                cleanFileName = cleanFileName.Replace("images/", "");
            }

            var filePath = Path.Combine(_environment.WebRootPath, "images", cleanFileName);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }

        private async Task LoadDropDownsAsync()
        {
            DepartmentList = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");
            JobTitleList = new SelectList(await _context.JobTitles.ToListAsync(), "Id", "Title");
        }
    }
}
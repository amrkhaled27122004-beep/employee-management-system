using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }

        // تم ضبط الاسم إلى FullName ليتوافق مع باقي أجزاء المشروع
        [Required(ErrorMessage = "برجاء إدخال اسم الموظف")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "برجاء إدخال البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "برجاء إدخال رقم الهاتف")]
        public string? PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "برجاء تحديد تاريخ التعيين")]
        public DateTime? HireDate { get; set; }

        [Required(ErrorMessage = "برجاء إدخال الراتب")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Salary { get; set; } = 0;

        [Required(ErrorMessage = "برجاء اختيار القسم")]
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        [Required(ErrorMessage = "برجاء اختيار المسمى الوظيفي")]
        public int? JobTitleId { get; set; }
        public JobTitle? JobTitle { get; set; }

        // تم ضبط الاسم إلى ProfileImagePath ليتوافق مع صفحة الـ Edit والصور
        public string? ProfileImagePath { get; set; }
    }
}
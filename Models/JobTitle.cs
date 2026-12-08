using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class JobTitle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "يرجى إدخال المسمى الوظيفي")]
        public string Title { get; set; } = string.Empty;

        public ICollection<Employee>? Employees { get; set; }
    }
}
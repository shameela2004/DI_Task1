using System.ComponentModel.DataAnnotations;

namespace DI_Task.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Department is Required")]
        public string Department { get; set; }
        [Range(10000, 100000, ErrorMessage = "Salary must be between 10000 and 100000")]
        public int Salary { get; set; }
    }
}

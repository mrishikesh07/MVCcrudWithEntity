using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
// public class Department
// {
//     public int Id { get; set; }
//     public string? Name { get; set; }
//     public ICollection<Employee>? Employees { get; set; }
// }

namespace MVCcrudWithEntity.Models
{
public class Employee
    {
        public int Id { get; set; }
        [Required]
        [DisplayName("Employee Name")]
         public string? Name { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }              
        public int DepartmentId { get; set; }
        [JsonIgnore]
        public Department? Department { get; set; }
    }
}
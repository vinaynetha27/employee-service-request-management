using System.ComponentModel.DataAnnotations;

namespace EmployeManagement.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public required string CategoryName { get; set; }
    }
}

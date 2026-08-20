using System.ComponentModel.DataAnnotations;

namespace EmployeManagement.Models
{
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required int CategoryId { get; set; }
        public required string Priority { get; set; }
        public required string Status { get; set; }
        public required int CreatedById { get; set; }
        public int? AssingedToId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

namespace EmployeManagement.DTOs
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? AssingedTo { get; set; } 
        public int CategoryId { get; set; }
        public int CreatedById { get; set; }
        public int? AssingedToId { get; set; }
    }
}

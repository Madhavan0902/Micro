namespace CelebrationPortal.API.DTOs
{
    public class EmployeeDto
    {
        public string EmpId { get; set; } = string.Empty;
        public string EmpName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? Location { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Status { get; set; } = "Pending";   
        public bool IsActive { get; set; }
    }
}
 
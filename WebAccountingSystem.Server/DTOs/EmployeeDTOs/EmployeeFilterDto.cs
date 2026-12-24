namespace WebAccountingSystem.Server.DTOs.EmployeeDTOs
{
    public class EmployeeFilterDto : PagedFilterDto
    {
        public string? GroupName { get; set; }
        public bool? IsActive { get; set; }
    }
}

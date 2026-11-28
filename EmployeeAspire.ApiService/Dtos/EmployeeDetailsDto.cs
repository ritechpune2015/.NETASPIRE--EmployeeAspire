namespace EmployeeAspire.ApiService.Dtos
{
    public class EmployeeDetailsDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentLocation { get; set; } = string.Empty;

    }
}

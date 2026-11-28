using EmployeeAspire.ApiService.Dtos;
using EmployeeAspire.ApiService.Models;
using EmployeeAspire.ApiService.Telemetry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAspire.ApiService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> Employees = [
            new Employee
        {
            Id = 1,
            Name = "Rahul",
            Email = "rahul@company.com",
            DepartmentId = 1
        },
        new Employee
        {
            Id = 2,
            Name = "Priya",
            Email = "priya@company.com",
            DepartmentId = 2
        },
        new Employee
        {
            Id = 3,
            Name = "Amit",
            Email = "amit@company.com",
            DepartmentId = 1
        }
        ];
        private readonly ILogger<EmployeeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly EmployeeMetrics _metrics;

        public EmployeeController(
            ILogger<EmployeeController> logger,
            IHttpClientFactory httpClientFactory,EmployeeMetrics metrics)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _metrics = metrics;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            this._logger.LogInformation("Employee Get All Called!");
            return Ok(Employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _metrics.RecordRequest();
            try
            {
                var employee = Employees
                    .FirstOrDefault(e => e.Id == id);
                if (employee == null)
                {
                    _metrics.RecordError();
                    _logger.LogWarning(
                        "Employee {EmployeeId} not found",
                        id);
                    return NotFound();
                }
                _logger.LogInformation(
                    "Employee {EmployeeId} retrieved successfully",
                    id);
                return Ok(employee);
            }
            finally
            {
                stopwatch.Stop();
                _metrics.RecordDuration(
                     stopwatch.Elapsed.TotalMilliseconds);
            }
        }


        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetEmployeeDetails(int id)
        {
            _logger.LogInformation(
                "Getting employee details for {EmployeeId}",
                id);
            var employee = Employees
                .FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }
            try
            {
                var client = _httpClientFactory
                    .CreateClient("DepartmentApi");
                var department = await client.GetFromJsonAsync<DepartmentDto>(
                    $"http://department-api/api/department/{employee.DepartmentId}");
                if (department == null)
                {
                    return NotFound("Department not found");
                }
                var result = new EmployeeDetailsDto
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Email = employee.Email,
                    DepartmentName = department.Name,
                    DepartmentLocation = department.Location
                };
                _logger.LogInformation(
                    "Employee details retrieved successfully");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve department details");
                return StatusCode(500,
                     new { message = "Unable to retrieve employee details" });
            }

        }
    }
}
using DepartmentApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        ILogger<DepartmentController> logger;
        private static readonly List<Department> Departments =
[
    new Department
        {
            Id = 1,
            Name = "IT",
            Location = "Pune"
        },
        new Department
        {
            Id = 2,
            Name = "HR",
            Location = "Mumbai"
        },
        new Department
        {
            Id = 3,
            Name = "Finance",
            Location = "Bangalore"
        }
];

        public DepartmentController(ILogger<DepartmentController> log)
        {
            this.logger = log;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            this.logger.LogInformation("Deparement Get All Called!!!");
            return Ok(Departments);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            this.logger.LogInformation("Department Get By ID Called");
            var department = Departments
                .FirstOrDefault(d => d.Id == id);

            if (department == null)
                return NotFound();

            return Ok(department);
        }

    }
}

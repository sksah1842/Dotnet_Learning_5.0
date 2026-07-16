using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController:ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello from Student API");
        }

        [HttpGet("welcome")]
        public string Welcome()
        {
            return "Welcome to ASP.NET Core";
        }

        [HttpGet("{id}")]
        public string GetStudent(int id)
        {
            return "Student Id : " + id;
        }
    }
}

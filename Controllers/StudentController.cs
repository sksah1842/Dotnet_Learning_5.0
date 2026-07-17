using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController:ControllerBase
    {
        //[HttpGet]
        //public IActionResult Get()
        //{
        //    return Ok("Hello from Student API");
        //}

        //[HttpGet("welcome")]
        //public string Welcome()
        //{
        //    return "Welcome to ASP.NET Core";
        //}

        //[HttpGet("{id}")]
        //public string GetStudent(int id)
        //{
        //    return "Student Id : " + id;
        //}

        
            [HttpGet]
            public IActionResult GetAllStudents()
            {
                return Ok(new string[]
                {
                "Sumit",
                "Rahul",
                "Aman"
                });
            }

            [HttpGet("{id}")]
            public IActionResult GetStudent(int id)
            {
                return Ok($"Student Id = {id}");
            }

            [HttpGet("name")]
            public IActionResult GetName()
            {
                return Ok("Sumit Kumar");
            }

            [HttpGet("college")]
            public IActionResult GetCollege()
            {
                return Ok("Galgotias University");
            }

            [HttpGet("course")]
            public IActionResult GetCourse()
            {
                return Ok("B.Tech CSE");
            }
        }
    }


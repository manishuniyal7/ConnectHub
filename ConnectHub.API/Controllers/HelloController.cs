using Microsoft.AspNetCore.Mvc;

namespace ConnectHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            //return Ok("Hello Manish! Welcome to ConnectHub 🚀");

            //return Ok(new {message ="Welcome to ConnectHub", Developer = "Manish", Version = "1.0"});
            return Ok(new { Name = "Manish", Role = "Backend Developer", Company = "Future Product Company", Experience = "ASP.NET Web Forms" });
        }
    }
}
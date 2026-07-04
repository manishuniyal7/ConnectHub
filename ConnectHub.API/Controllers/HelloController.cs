//using Microsoft.AspNetCore.Mvc;

//namespace ConnectHub.API.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class HelloController : ControllerBase
//    {
//        [HttpGet]
//        public IActionResult Get()
//        {
//            //return Ok("Hello Manish! Welcome to ConnectHub 🚀");

//            //return Ok(new {message ="Welcome to ConnectHub", Developer = "Manish", Version = "1.0"});
//            return Ok(new { Name = "Manish", Role = "Backend Developer", Company = "Future Product Company", Experience = "ASP.NET Web Forms" });
//        }
//    }
//}

using ConnectHub.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConnectHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        private readonly GreetingService _greetingService;

        public HelloController(GreetingService greetingService)
        {
            _greetingService = greetingService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Message = _greetingService.GetGreeting(),
                Developer = "Manish"
            });
        }
    }
}
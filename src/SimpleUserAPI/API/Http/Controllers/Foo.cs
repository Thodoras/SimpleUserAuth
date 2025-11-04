using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace SimpleUserAPI.API.Http.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FooController : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles="User")]
        public IActionResult Get()
        {
            return Ok("Some response");
        }
    }
}
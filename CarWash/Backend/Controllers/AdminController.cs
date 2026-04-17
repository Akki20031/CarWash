using Microsoft.AspNetCore.Mvc;
using OnDemandCarWash.Api.Admin;

namespace OnDemandCarWash.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;

        public AdminController(IAdminService service)
        {
            _service = service;
        }

        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            return Ok(_service.Dashboard());
        }
    }
}

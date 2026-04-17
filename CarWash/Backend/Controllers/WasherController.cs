using Microsoft.AspNetCore.Mvc;
using OnDemandCarWash.Api.Washers;

namespace OnDemandCarWash.Api.Controllers
{
    [ApiController]
    [Route("api/washer")]
    public class WasherController : ControllerBase
    {
        private readonly IWasherService _service;

        public WasherController(IWasherService service)
        {
            _service = service;
        }

        [HttpGet("jobs")]
        public IActionResult Jobs()
        {
            return Ok(_service.GetJobs());
        }
    }
}

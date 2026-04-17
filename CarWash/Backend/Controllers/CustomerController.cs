using Microsoft.AspNetCore.Mvc;
using OnDemandCarWash.Api.Customers;

namespace OnDemandCarWash.Api.Controllers
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        [HttpPost("book")]
        public IActionResult Book()
        {
            return Ok(_service.BookWash());
        }
    }
}

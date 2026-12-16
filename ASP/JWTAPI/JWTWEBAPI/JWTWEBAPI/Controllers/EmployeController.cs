using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeController : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            var employeeDetails = new
            {
                FirstName = "Ram",
                LastName = "Ji"
            };
            return Ok(employeeDetails);
        }


        [HttpPost]
        public IActionResult Post()
        {
            return Ok();
        }


        [HttpPut]
        public IActionResult Put()
        {
            return Ok();
        }

        [HttpDelete]
        public IActionResult Delete()
        {
            return Ok();
        }





    }
}

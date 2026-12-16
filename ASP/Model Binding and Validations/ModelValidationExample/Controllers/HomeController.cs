namespace MModelValidationExample.Controllers;

using Microsoft.AspNetCore.Mvc;
using ModelValidationExample.Models;



public class HomeController : Controller
{  

    [Route("register")]  
    public IActionResult Index(Person person,[FromHeader(Name ="User-Agent")] string UserAgent,
    [FromBody]Student student)
    {   
       if(!ModelState.IsValid)
        {   
            List<string>errorsList=new List<string>();
            // foreach(var value in ModelState.Values)
            // {
            //     foreach(var error in value.Errors)
            //     {
            //         errorsList.Add(error.ErrorMessage);
            //     }
            // }

            // ModelState.Values.SelectMany(value => value.Errors).Select(err =>
            // err.ErrorMessage).ToList();

            string errors=string.Join("\n",
             ModelState.Values.SelectMany(value => value.Errors)
             .Select(err =>err.ErrorMessage));


           //ControllerContext.HttpContext.Request.Headers["key"]

           // string errors=string.Join("\n",errorsList);

            return BadRequest(errors);
        }
        return Content($"{person},{UserAgent}");
    }
}
namespace MModelValidationExample.Controllers;


using Microsoft.AspNetCore.Mvc;
using ModelValidationExample.Models;

public class StudentController : Controller
{


     [Route("bindcheck")]
    public IActionResult Index([Bind(nameof(Person.PersonName),nameof(Person.Email),nameof(Person.Password),nameof(Person.ConfirmPassword))]Person person)
    {   
       if(!ModelState.IsValid)
        {   
            List<string>errorsList=new List<string>();
          

            string errors=string.Join("\n",
             ModelState.Values.SelectMany(value => value.Errors)
             .Select(err =>err.ErrorMessage));




            return BadRequest(errors);
        }
        return Content($"{person}");
    }
    
}
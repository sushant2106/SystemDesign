
namespace IActionExample.Controllers;

using Microsoft.AspNetCore.Mvc;


public class HomeController : Controller
{   
    [Route("bookstore/")]

   // [Route("bookstore/{bookid?}/{isloggedin?}")]  //using Route Parameter
    public IActionResult Index(int? bookid,bool? isloggedin)
    {
        if (bookid.HasValue ==false)
        {
           return   BadRequest("Book id is not supplied");
        }

        if (bookid<=0)
        {

           return BadRequest("Bookid can't be less than or equal to 0");
        }


         if(bookid <= 0)
        {
          
          return BadRequest("Bookid can't be empty or null");
        }

        if(bookid > 1000)
        {
       
           return NotFound("Book id can't be greater than 1000");
        }

        if (isloggedin == false)
        {
            

           return StatusCode(401);//resposnse body is empty

        }

        
        return Content($"Book id: {bookid}","text/plain");

       




    }
}
using Microsoft.AspNetCore.Mvc;
using IActionExample.Models;

namespace IActionExample.Controllers;


public class HouseController : Controller
{
    [Route("housestore/{bookid?}/{isloggedin?}")]
    public IActionResult Index([FromRoute]int? bookid,[FromRoute]bool? isloggedin)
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
   
   [Route("getdetail/{id?}/{name?}")]
    public IActionResult getData([FromQuery]int? id,[FromQuery]string? name)
    {
          if (id.HasValue ==false )
        {
           return   BadRequest("Book id is not supplied");
        }

        if(name == null)
        {
             return BadRequest("name is null");
        }

        return  Content($"name is {name} and id is {id}");

    }


    
    [Route("usingModels/{id?}/{name?}")]
    public IActionResult useModel([FromQuery]int? id,[FromQuery]string? name,[FromQuery]Book book)
    {
          if (id.HasValue ==false )
        {
           return   BadRequest("Book id is not supplied");
        }

        if(name == null)
        {
             return BadRequest("name is null");
        }

        return  Content($"name is {name} and id is {id}");

    }

       
    
}
namespace IActionExample.Controllers;
using Microsoft.AspNetCore.Mvc;


public class HomeController : Controller
{   
    [Route("bookstore")]
    public IActionResult Index()
    {
        if (!Request.Query.ContainsKey("bookid"))
        {
           // return Content("Book id is not supplied") ;
          //new BadRequest();
           return   BadRequest("Book id is not supplied");
        }

        if (string.IsNullOrEmpty(Convert.ToString(Request.Query["bookid"])))
        {
           // return Content("Bookid can't be empty or null");

           return BadRequest("Bookid can't be empty or null");
        }

        //Book id should  be betweeen 1 to 1000

        int bookId=Convert.ToInt16(ControllerContext.HttpContext.Request.Query["bookid"]);
         
         if(bookId <= 0)
        {
          //  return Content("Book id can't be less than or equal to zero");
          return BadRequest("Bookid can't be empty or null");
        }

        if(bookId > 1000)
        {
           // return Content("Book id can't be greater than 1000");

           return NotFound("Book id can't be greater than 1000");
        }

        if (!Convert.ToBoolean(Request.Query["isloggedin"]))
        {
            // Response.StatusCode=401;
            // return Content("User must be authenticated");

           // return Unauthorized("User must be authenticated");

           return StatusCode(401);//resposnse body is empty

        }

        


        //return File("/sample.pdf","application/pdf");
       

      //  return new RedirectToActionResult("Books",
      //  "Store",new { }); //302 - Temporaray Redirection 
      //short version for this 
      //  return RedirectToAction("Books","Store",new {id=1 });


   //##################################

      //  return new RedirectToActionResult("Books",
      //  "Store",new { },true); //however while making True - 301 Moved PerManently 

      return RedirectToActionPermanent("Books","Store",new {id=bookId });

       //above is ShortHand Method 


  // Now Local Redirection 
    //   return new LocalRedirectResult($"store/books/{bookId}");  only local url is allowed
        
        //return LocalRedirect($"store/books/{bookId}")  both work in 302 
      

      //for 301
      // return new LocalRedirectResult($"store/books/{bookId}",true);
      //return LocalRedirectPermanent($"store/books/{bookId}") 


      //Now you can use any url redirect 

    //  return  Redirect($"store/books/{bookId})
     // return RedirectPermanent($"store/books/{bookId});

    }
}
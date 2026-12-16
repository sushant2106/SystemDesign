using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;

namespace ControllerExample.Controllers;
using ControllerExample.Models;

//Method Register as Action Method

[Controller]  //Optional as we have use Controller in class suffix
public class HomeController : Controller
{   
    [Route("Home")] //Attribute Routing
    [Route("/")]
    public ContentResult Index()
    {
        // return new ContentResult()
        // {
        //     Content ="Hello from Index",ContentType="text/plain"
        // };

        return Content("Hello from Index","text/plain"); //short version of above one 
    }
    // public string Index()
    // {
    //      return "Hello from Index";
    // }


      [Route("person")]
      public JsonResult Person()
     {
        Person person=new Person()
        {
            Id=Guid.NewGuid(),
            FirstName="Sachin",
            LastName="Gupta",
            Age=25
        };

     // return new JsonResult(person);

     return Json(person);

     }


     [Route("file-download")] //within the same folder 
     public VirtualFileResult FileDownload()
    {
        return  new VirtualFileResult("/sample.pdf"
        ,"application/pdf");
    }

   [Route("file-download2")]
    public PhysicalFileResult FileDownload2()
    {
        return new PhysicalFileResult(@"c:\aspnetcore\sample.pdf","application/pdf");
    }

    [Route("file-download3")]
    public FileContentResult FileDownload3()
    {
        byte[] bytes=System.IO.File.ReadAllBytes(@"c:\aspnetcore\sample.pdf");

      //  return new FileContentResult(bytes,"application/pdf");

      return File(bytes,"application/pdf");
    }






    
    [Route("about")]
    public string About()
    {
        return "Hello from About";
    }


    [Route("contact-us/{mobile:regex(^\\d{{10}}$)}")]
    public  string Contact()
    {
        return "Hello From Contact";
    }




    
}
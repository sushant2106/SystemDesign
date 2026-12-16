using Microsoft.AspNetCore.Mvc;

namespace EnvironmentsExample.Controllers;

public class HomeController : Controller
{
    private readonly IWebHostEnvironment _webHostEnviornment;

    public HomeController(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnviornment=webHostEnvironment;
    }

    [Route("/")]
    public IActionResult Index()
    {   
        ViewBag.CurrentEnvironment=_webHostEnviornment.EnvironmentName;
        return View();
    }
     
    
    // [Route("some -route")]
    // public IActionResult Other()
    // {
    //     return View();
    // }
}
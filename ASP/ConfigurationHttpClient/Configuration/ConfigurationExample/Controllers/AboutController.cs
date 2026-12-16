using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ConfigurationExample.Controllers;


public class AboutController : Controller
{
    
    private readonly WeatherApiOptions _options;

    
    public AboutController(IOptions<WeatherApiOptions> weatherApiOptions)
    {
        _options=weatherApiOptions.Value;
    }
   [Route("/about")]
    public IActionResult Index()
    {
        ViewBag.SecredId=_options.ClientSecret;

        return View();

    }
}
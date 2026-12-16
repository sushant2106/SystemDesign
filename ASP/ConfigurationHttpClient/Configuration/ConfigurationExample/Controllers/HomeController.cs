using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace ConfigurationExample.Controllers;



public class HomeController : Controller
{
    
    private readonly IConfiguration _configuration;

    public HomeController(IConfiguration configuration)
    {
        _configuration=configuration;
    }

   
   [Route("/")]
    public IActionResult Index()
    {
      ViewBag.MyKey = _configuration["MyKey"];
      ViewBag.MyAPIKey = _configuration.GetValue("MyAPIKey", "the default key");
                       
      ViewBag.ClinetId =_configuration["weatherapi:ClinetId"];
      ViewBag.ClientSecret=_configuration.GetValue("weatherapi:ClientSecret","secret key not found");
      

      //alternative way 

      
      IConfigurationSection wetherapiSection = _configuration.GetSection("weatherapi");

      ViewBag.ClientID1 = wetherapiSection["ClientID"];

      ViewBag.ClientSecret2 = wetherapiSection["ClientSecret"];
    

    //Using Option Class 
    
    WeatherApiOptions options=_configuration.GetSection("weatherapi").Get<WeatherApiOptions>()!;
    ViewBag.ClientID3=options.ClinetId;
    ViewBag.ClientID4=options.ClientSecret;


    //Using BindMethod
    //Bind loads Configuration value into Existing Options Object 

    // WeatherApiOptions options2=new WeatherApiOptions();
    // _configuration.GetSection("weatherapi").Bind(options2);
    

    return View();
   

    }

}
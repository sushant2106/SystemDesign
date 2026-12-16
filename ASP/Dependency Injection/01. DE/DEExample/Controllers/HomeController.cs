namespace DEExample.Controllers;
using Services;
using ServiceContracts;

using Microsoft.AspNetCore.Mvc;

public class HomeController: Controller{
    
    // private readonly CitiesService _citiesservice;

    private readonly ICitiesService _citiesservice1;
    private readonly ICitiesService _citiesservice2;

    private readonly ICitiesService _citiesservice3;

    private readonly IServiceScopeFactory _serviceScopeFactory;



    public HomeController(ICitiesService citiesService1,ICitiesService citiesService2,ICitiesService citiesService3
    ,IServiceScopeFactory serviceScope)
    {
        // _citiesservice=new CitiesService();
        _citiesservice1=citiesService1;  //constructor injection 
        _citiesservice2=citiesService2;
        _citiesservice3=citiesService3;
        _serviceScopeFactory=serviceScope;
    }


    [Route("/")]
    public IActionResult Index()
    {   
        List<string>cities=_citiesservice1.GetCities();
        ViewBag.InstaneId_CitiesService_1=_citiesservice1.ServiceInstanceId;
        ViewBag.InstaneId_CitiesService_2=_citiesservice2.ServiceInstanceId;
        ViewBag.InstaneId_CitiesService_3=_citiesservice3.ServiceInstanceId;

        using (IServiceScope scope = _serviceScopeFactory.CreateScope())
        {
            //InjecT CitesService
         ICitiesService citiesService=scope.ServiceProvider.GetRequiredKeyedService<ICitiesService>("cities");
           ViewBag.z=citiesService.ServiceInstanceId;
        }

        //end of scope it 

        return View(cities);
    }


    
    // [Route("book")]
    // public IActionResult getBook([FromServices]ICitiesService _citiesService)
    // {  
    //     //Method injection
    //     List<string>cities=_citiesservice.GetCities();
    //     return View(cities);

    //     //using this we can recive the instance of class in particular method
    //     //rather than in whole class 
    // }


    
}
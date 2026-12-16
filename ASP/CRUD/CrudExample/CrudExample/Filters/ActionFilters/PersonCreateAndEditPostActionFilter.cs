
namespace CrudExample.Filters.ActionFilters;

using CrudExample.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTO;
using ServiceContracts;
public class PersonCreateAndEditPostActionFilter : IAsyncActionFilter
{    
    private readonly ICountriesService _countriesService;

    public PersonCreateAndEditPostActionFilter(ICountriesService countriesService)
    {
        _countriesService=countriesService;
    }
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    { 
       if (context.Controller is PersonsController personsController)
        {
            if (!personsController.ModelState.IsValid)
         {
        List<CountryResponse> countries =await _countriesService.GetAllCountries();
        personsController.ViewBag.Countries = countries;

        personsController.ViewBag.Errors = personsController.ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
        var personRequest=context.ActionArguments["personRequest"];
        context.Result=personsController.View(personRequest); //shot-circuit or skip method
        }
        else
        {
                await next();
        }
     
        }
        await next();

    }
}
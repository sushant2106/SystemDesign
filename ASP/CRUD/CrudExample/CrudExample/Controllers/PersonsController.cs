namespace CrudExample.Controllers;

using Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Filters.ActionFilters;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using CrudExample.Filters.AuthorizationFilter;
using Microsoft.AspNetCore.Mvc.Rendering;
using CrudExample.Filters.ResultFilter;
using CrudExample.Filters.ExceptionFilters;

[Route("[controller]")]
[TypeFilter(typeof(ResponseHeaderActionFilter),Arguments =new object[]
    {
     "X-Custom-Key","Custom-Value",3
    },Order =3)]
[TypeFilter(typeof(HandleExceptionFilter))]
public class PersonsController : Controller
{
    
    private readonly IPersonsService _personsService;
    private readonly ICountriesService _countriesService;

    private readonly ILogger<Person> _logger;

    //constructor
    public PersonsController(IPersonsService personsService, ICountriesService countriesService,ILogger<Person> logger)
    {
      _personsService = personsService;
      _countriesService = countriesService;
      _logger=logger;
    }
    
    [Route("[action]")]
    [Route("/")]
    [TypeFilter(typeof(PersonListActionFilter),Order =4)]
    [TypeFilter(typeof(ResponseHeaderActionFilter),Arguments =new object[]
    {
     "X-Custom-Key","Custom-Value",4
    },Order =1)]
    public async  Task<IActionResult> Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
    {
      //Search

      _logger.LogInformation("Index action method PersonController");

      _logger.LogDebug($"searchBy: {searchBy}, searchString: {searchString}");

      ViewBag.SearchFields = new Dictionary<string, string>()
      {
        { nameof(PersonResponse.PersonName), "Person Name" },
        { nameof(PersonResponse.Email), "Email" },
        { nameof(PersonResponse.DateOfBirth), "Date of Birth" },
        { nameof(PersonResponse.Gender), "Gender" },
        { nameof(PersonResponse.CountryID), "Country" },
        { nameof(PersonResponse.Address), "Address" }
      };
      List<PersonResponse> persons = await _personsService.GetFilteredPersons(searchBy, searchString);
      ViewBag.CurrentSearchBy = searchBy;
      ViewBag.CurrentSearchString = searchString;

      //Sort
      List<PersonResponse> sortedPersons = await _personsService.GetSortedPersons(persons, sortBy, sortOrder);
      ViewBag.CurrentSortBy = sortBy;
      ViewBag.CurrentSortOrder = sortOrder.ToString();

      return View(sortedPersons); //Views/Persons/Index.cshtml
      
    }

    [Route("[action]")]
    [HttpGet]
     [TypeFilter(typeof(ResponseHeaderActionFilter),Arguments =new object[]
    {
     "my-key","my-Value"
    })]
    public async Task<IActionResult> Create()
    {
      List<CountryResponse> countries = await _countriesService.GetAllCountries();
      ViewBag.Countries = countries;

      return View();
    }

    [HttpPost]
    [Route("[action]")]
    [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]
    public async Task<IActionResult> Create(PersonAddRequest personRequest)
    {
      // if (!ModelState.IsValid)
      // {
      //   List<CountryResponse> countries =await _countriesService.GetAllCountries();
      //   ViewBag.Countries = countries;

      //   ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
      //   return View(personRequest);
      // }

      //call the service method
      PersonResponse personResponse =await _personsService.AddPerson(personRequest);
      
      //navigate to Index() action method (it makes another get request to "persons/index"
      return RedirectToAction("Index", "Persons");
    }

  
  [HttpGet]
  [Route("[action]/{personID}")] //Eg: /persons/edit/1
  // [TypeFilter(typeof(TokenAuthorizationFilter))]
   [TypeFilter(typeof(TokenResultFilte))]
  public async Task<IActionResult> Edit(Guid personID) 
  {
   PersonResponse? personResponse = await _personsService.GetPersonByPersonID(personID);
   if (personResponse == null)
   {
    return RedirectToAction("Index");
   }

   PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();

   List<CountryResponse> countries = await _countriesService.GetAllCountries();
   ViewBag.Countries = countries.Select(temp =>new SelectListItem() { Text = temp.CountryName, Value = temp.CountryID.ToString() });
 
   return View(personUpdateRequest);
  }


}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitiesManager.Web.Models;
using CitiesManager.Web.Entities;
using Asp.Versioning;
namespace CitiesManager.Web.Controllers.v2;


[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("2.0")]
[ApiExplorerSettings(GroupName = "v2")]
public class CitiesController : ControllerBase
{
    private readonly AppliCationDbContext _context;
    public CitiesController(AppliCationDbContext context)
    {
        _context = context;
    }

    // GET: api/City
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<string>>> GetCity()
    {
        return await _context.Cities.OrderBy(temp => temp.CityName)
            .Select(city => city.CityName)
            .ToListAsync();
    }



 
    
    

   
  
}

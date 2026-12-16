using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitiesManager.Web.Models;
using CitiesManager.Web.Entities;
using Asp.Versioning;
namespace CitiesManager.Web.Controllers.v1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiExplorerSettings(GroupName = "v1")]
public class CitiesController : ControllerBase
{
    private readonly AppliCationDbContext _context;
    public CitiesController(AppliCationDbContext context)
    {
        _context = context;
    }

    // GET: api/City
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<City>>> GetCity()
    {
        return await _context.Cities.OrderBy(temp => temp.CityName).ToListAsync();
    }

    // GET: api/City/5
 
    [HttpGet("{cityid}")]
    public async Task<ActionResult<City>> GetCity(System.Guid cityid)
    {
        var city = await _context.Cities.FindAsync(cityid);

        if (city == null)
        {
            return NotFound();  //404
        }

        return city;
    }
    
    // PUT: api/City/5

 
    [HttpPut("{cityid}")]
    public async Task<IActionResult> PutCity(System.Guid? cityid,[Bind(nameof(City.CityId),nameof(City.CityName))] City city)
    {  
        //if(ModelState.IsValid == false)
        //{
        //    return ValidationProblem(ModelState);
        //}

        if (cityid != city.CityId)
        {
            return Problem(detail : $"Route cityid {cityid} does not match with city.CityId {city.CityId}",
                statusCode : 400, title : "Invalid City ID");

           // return BadRequest();
        }

        //_context.Entry(city).State = EntityState.Modified;

        var existingCity = await _context.Cities.FindAsync(cityid);
        if (existingCity == null)
        {
            return NotFound();
        }
        existingCity.CityName = city.CityName;


        try
        {   
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CityExists(cityid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

   
    [HttpPost] 
    public async Task<ActionResult<City>> PostCity(City city) //[Bind(nameof(City.CityId), nameof(City.CityName))] City city)
    {
        _context.Cities.Add(city);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCity", new { cityid = city.CityId }, city);//api/Citiy/{CityId}
    }

    // DELETE: api/City/5
    [HttpDelete("{cityid}")]
    public async Task<IActionResult> DeleteCity(System.Guid? cityid)
    {
        var city = await _context.Cities.FindAsync(cityid);
        if (city == null)
        {
            return NotFound();
        }

        _context.Cities.Remove(city);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CityExists(System.Guid? cityid)
    {
        return _context.Cities.Any(e => e.CityId == cityid);
    }
}

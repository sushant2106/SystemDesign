using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTO;
using RepositoryContracts;

namespace Services;

public class CountriesService : ICountriesService
{   
   

   //private readonly List<Country> _countries;
    
    // private readonly PersonsDbContext _db;

 
    private readonly ICountriesRepository _countriesRepository;

    public CountriesService(ICountriesRepository countriesRepository)
    {
        _countriesRepository=countriesRepository;
    }


//    public CountriesService(PersonsDbContext personsDbContext)
//     {
//       //  _countries=new List<Country>();
        
//         _db=personsDbContext;



        // if (initialize)
        // {
        // _countries.AddRange(new List<Country>() {
        // new Country() {  CountryID = Guid.Parse("000C76EB-62E9-4465-96D1-2C41FDB64C3B"), CountryName = "USA" },

        // new Country() { CountryID = Guid.Parse("32DA506B-3EBA-48A4-BD86-5F93A2E19E3F"), CountryName = "Canada" },

        // new Country() { CountryID = Guid.Parse("DF7C89CE-3341-4246-84AE-E01AB7BA476E"), CountryName = "UK" },

        // new Country() { CountryID = Guid.Parse("15889048-AF93-412C-B8F3-22103E943A6D"), CountryName = "India" },

        // new Country() { CountryID = Guid.Parse("80DF255C-EFE7-49E5-A7F9-C35D7C701CAB"), CountryName = "Australia" }
        // }); 
        // }
    //}


    public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
    {  
        if (countryAddRequest == null)throw new ArgumentNullException(nameof(countryAddRequest));
       

       if(countryAddRequest.CountryName == null)
        {
            throw new ArgumentException(nameof(countryAddRequest.CountryName));
        }
        
        // if(_db.Countries.Count(temp => temp.CountryName == countryAddRequest.CountryName) > 0)
        // {
        //     throw new ArgumentException("Given Country name already exists");
        // }

        //  if(await _db.Countries.CountAsync(temp => temp.CountryName == countryAddRequest.CountryName) > 0)
        // {
        //     throw new ArgumentException("Given Country name already exists");
        // }

         if(await _countriesRepository.GetCountryByCountryName(countryAddRequest.CountryName)!=null)
        {
            throw new ArgumentException("Given Country name already exists");
        }

        Country country=countryAddRequest.ToCountry();

        country.CountryID=Guid.NewGuid();

       // _db.Countries.Add(country);
        // _db.SaveChanges();
      //  await _db.SaveChangesAsync();
      await _countriesRepository.AddCountry(country);

        return country.ToCountryResponse();


    }

    public async Task<List<CountryResponse>> GetAllCountries()
    {
     
        //   return _db.Countries.Select( country => country.ToCountryResponse()).ToList();

       // return await _db.Countries.Select( country => country.ToCountryResponse()).ToListAsync();

          List<Country> countries = await _countriesRepository.GetAllCountries();
   return countries
     .Select(country => country.ToCountryResponse()).ToList();

    }

    public async Task<CountryResponse?> GetCountryByCountryID(Guid? countryID)
    {
        if(countryID == null)
        {
            return null;
        }

    // Country? country_response_from_list=await _db.Countries.FirstOrDefaultAsync(temp => temp.CountryID==countryID);
    
       Country? country_response_from_list = await _countriesRepository.GetCountryByCountryID(countryID.Value);

     if(country_response_from_list == null)
    {
            return null;
    }

    return country_response_from_list.ToCountryResponse();

    }
    
}

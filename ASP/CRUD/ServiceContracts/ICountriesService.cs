using ServiceContracts.DTO;

namespace ServiceContracts;
/// <summary>
/// Business Logic 
/// </summary>
public interface ICountriesService
{
 
   Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest);

   Task<List<CountryResponse>> GetAllCountries();

   Task<CountryResponse?> GetCountryByCountryID(Guid? countryID);
   
   
}

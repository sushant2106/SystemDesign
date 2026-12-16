namespace ServiceContracts.DTO;
using Entities;

/// <summary>
/// DTO class Adding a New Country
/// </summary>
public class CountryAddRequest
{
    
    public string? CountryName {get;set;}


    public Country ToCountry()
    {
        return new Country()
        {
            CountryName=this.CountryName
        };
    }

}
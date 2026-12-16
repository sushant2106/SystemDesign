using System.ComponentModel.DataAnnotations;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services.Helpers;
using RepositoryContracts;

namespace Services;

public class PersonsService : IPersonsService
{     
   // private readonly List<Person> _persons;

  // private readonly PersonsDbContext _db;

      private readonly IPersonsRepository _personsRepository;


  

    // private readonly ICountriesService __countriesService;

    private readonly ILogger<PersonsService> _logger;

    // public PersonsService(PersonsDbContext personsDbContex,ICountriesService countriesService,ILogger<PersonsService>logger)
    // {
    //     // _persons=new List<Person>();
    //     _db=personsDbContex;
    //     __countriesService=countriesService;
    //     _logger=logger;
   

    // }

  public PersonsService(IPersonsRepository personsRepository,ILogger<PersonsService>logger)
  {
   _personsRepository = personsRepository;
   _logger=logger;
  }

    private PersonResponse ConvertPersonToPersonResponse(Person person)
    {
        PersonResponse personResponse=person.ToPersonResponse();
        // personResponse.Country=__countriesService.GetCountryByCountryID(person.CountryID)?.CountryName;
        personResponse.Country=person.Country?.CountryName ;
       
       
       
        return personResponse;
        
    }
    public async Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest)
    {
        
        if(personAddRequest == null)
        {
            throw new ArgumentNullException(nameof(personAddRequest));
        }

      

        ValidationHelper.Modelvalidation(personAddRequest);

        Person person=personAddRequest.ToPerson();

        person.PersonID=Guid.NewGuid();

        // _db.Persons.Add(person);
        // await _db.SaveChangesAsync();

        await _personsRepository.AddPerson(person);

      //  _db.sp_InsertPerson(person);
        return ConvertPersonToPersonResponse(person);
    }

    public async  Task<List<PersonResponse>> GetAllPersons()
    {  
      _logger.LogInformation("GetAllPersons of PersonService");
      
     // var persons=_db.Persons.Include("Country").ToList();
    //  return await _db.Persons.Select(temp => temp.ToPersonResponse()).ToListAsync();
       

     // return _db.sp_GetAllPersons().Select(tmp =>tmp.ToPersonResponse()).ToList();

       var persons = await _personsRepository.GetAllPersons();

   return persons
     .Select(temp => temp.ToPersonResponse()).ToList();
    }

    public async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
    {
        if(personID == null)
        {
            return null;
        }

     //   Person? person=await _db.Persons.FirstOrDefaultAsync(temp=> temp.PersonID==personID);
            Person? person = await _personsRepository.GetPersonByPersonID(personID.Value);

        if(person == null) return null;

        return person.ToPersonResponse();
    }

    public async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
    { 
      _logger.LogInformation("GetFilltered person of repsiotry..");

      List<PersonResponse> allPersons = await GetAllPersons();
      List<PersonResponse> matchingPersons = allPersons;

       if (string.IsNullOrEmpty(searchBy) || string.IsNullOrEmpty(searchString))
        return matchingPersons;

        switch (searchBy)
      {
        case nameof(Person.PersonName):
          matchingPersons = allPersons.Where(temp =>
          (!string.IsNullOrEmpty(temp.PersonName)?
          temp.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
          break;

        case nameof(Person.Email):
          matchingPersons = allPersons.Where(temp =>
          (!string.IsNullOrEmpty(temp.Email) ?
          temp.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
          break;


        case nameof(Person.DateOfBirth):
          matchingPersons = allPersons.Where(temp =>
          (temp.DateOfBirth != null) ?
          temp.DateOfBirth.Value.ToString("dd MMMM yyyy").Contains(searchString, StringComparison.OrdinalIgnoreCase) : true).ToList();
          break;

        case nameof(Person.Gender):
          matchingPersons = allPersons.Where(temp =>
          (!string.IsNullOrEmpty(temp.Gender) ?
          temp.Gender.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
          break;

        case nameof(Person.CountryID):
          matchingPersons = allPersons.Where(temp =>
          (!string.IsNullOrEmpty(temp.Country) ?
          temp.Country.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
          break;

        case nameof(Person.Address):
          matchingPersons = allPersons.Where(temp =>
          (!string.IsNullOrEmpty(temp.Address) ?
          temp.Address.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList();
          break;

        default: matchingPersons = allPersons; break;
      }
      return matchingPersons;


    }

public async Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
    {
       _logger.LogInformation("GetSortedPerson of PersonService");

      if (string.IsNullOrEmpty(sortBy))
        return allPersons;

      List<PersonResponse> sortedPersons = (sortBy, sortOrder) switch
      {
        (nameof(PersonResponse.PersonName), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.PersonName, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.PersonName), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.PersonName, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Email), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Email, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Email), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Email, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.DateOfBirth), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.DateOfBirth).ToList(),

        (nameof(PersonResponse.DateOfBirth), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.DateOfBirth).ToList(),

        (nameof(PersonResponse.Age), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Age).ToList(),

        (nameof(PersonResponse.Age), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Age).ToList(),

        (nameof(PersonResponse.Gender), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Gender, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Gender), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Gender, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Country), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Country, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Country), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Country, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Address), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Address, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Address), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Address, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.ReceiveNewsLetters), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.ReceiveNewsLetters).ToList(),

        (nameof(PersonResponse.ReceiveNewsLetters), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.ReceiveNewsLetters).ToList(),

        _ => allPersons
      };

      return sortedPersons;
    }

   public async Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest)
    {
      if (personUpdateRequest == null)
        throw new ArgumentNullException(nameof(Person));

      //validation

      ValidationHelper.Modelvalidation(personUpdateRequest);

      //get matching person object to update
     // Person? matchingPerson =await  _db.Persons.FirstOrDefaultAsync(temp => temp.PersonID == personUpdateRequest.PersonID);
       Person? matchingPerson = await _personsRepository.GetPersonByPersonID(personUpdateRequest.PersonID);
      if (matchingPerson == null)
      {
        throw new ArgumentException("Given person id doesn't exist");
      }

      //update all details
      matchingPerson.PersonName = personUpdateRequest.PersonName;
      matchingPerson.Email = personUpdateRequest.Email;
      matchingPerson.DateOfBirth = personUpdateRequest.DateOfBirth;
      matchingPerson.Gender = personUpdateRequest.Gender.ToString();
      matchingPerson.CountryID = personUpdateRequest.CountryID;
      matchingPerson.Address = personUpdateRequest.Address;
      matchingPerson.ReceiveNewsLetters = personUpdateRequest.ReceiveNewsLetters;
      
      // await _db.SaveChangesAsync();
      await _personsRepository.UpdatePerson(matchingPerson); //UPDATE

      return matchingPerson.ToPersonResponse();
    }

    public async Task<bool> DeletePerson(Guid? personID)
    {
      if (personID == null)
      {
        throw new ArgumentNullException(nameof(personID));
      }

    //  Person? person = _db.Persons.FirstOrDefault(temp => temp.PersonID == personID);
       

      Person? person = await  _personsRepository.GetPersonByPersonID(personID.Value);
      if (person == null)
        return false;

      //  _db.Persons.Remove(_db.Persons.First(temp => temp.PersonID == personID));
      // await _db.SaveChangesAsync();
      
      await _personsRepository.DeletePersonByPersonID(personID.Value);

      return true;
    }
  
}
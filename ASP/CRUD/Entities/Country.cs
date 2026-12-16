namespace Entities;
using System.ComponentModel.DataAnnotations;
/// <summary>
///  Domian Model for Country
/// </summary>

public class Country
{
    
    [Key]
    public Guid CountryID { get; set; }
     
       
     public string? CountryName { get; set; }


    public virtual ICollection<Person>? Person {get;set;}

}

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ModelValidationExample.Models;

public class Student : IValidatableObject
{
    [Required(ErrorMessage ="Enter your {0}")]
    [DisplayName("first_name")]
    public string FirstName {get;set;} ="User";
    
    public DateTime? DateOfBirth {get;set;}

    public int? Age {get;set;}
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        
        if(DateOfBirth.HasValue == false && Age.HasValue == false)
        {
          yield  return new ValidationResult("Either Dob or Age Must be supplied..", new[]{nameof(Age) });
        }
    }


}
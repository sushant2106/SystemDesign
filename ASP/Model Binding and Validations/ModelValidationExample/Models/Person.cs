using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ModelValidationExample.CustomValidators;

namespace ModelValidationExample.Models;

public class Person
{
    // [Required(ErrorMessage = "Person can'nt be empty or null ")]

    [Required(ErrorMessage = "{0} can'nt be empty or null ")]
    [Display(Name ="Perosn Name")]
    [StringLength(40,MinimumLength =3,ErrorMessage ="{0} should be between {2} and {1} Characters long")]
    [RegularExpression("^[A-Za-z .]*$", ErrorMessage = "{0} can contain only letters, spaces and dots")]
    public string? PersonName { get; set; }

      
    [EmailAddress(ErrorMessage ="{0} email should be a proper address")]
    public string? Email { get; set; }
    
    [Required(ErrorMessage = "{0} is required")]
    [Phone(ErrorMessage = "Invalid {0} number")]
    public string? Phone { get; set; }

    [Required(ErrorMessage ="{0} can't be blank")]
    public string? Password { get; set; }

    [Required(ErrorMessage ="{0} can't be blank")]
    [Compare("Password",ErrorMessage="{0} and {1}  do not match")]
    [Display(Name ="Re-enter Password")]
    public string? ConfirmPassword { get; set; }
    
    [Range(0,999.99,ErrorMessage ="{0} should be in the range betweem {1} and {2}")]
  //  [ValidateNever]
    public double? Price { get; set; }

    
    [MinimumYearValidator(2000,ErrorMessage ="Date of Birth should not be less than 2000 yyy-MM-dd and yours is {0} ")]
    //[BindNever]
    public DateTime? DateOfBirth {get; set;}


    public DateTime ? FromDate {get;set;}

    [DateRangeValidator("FromDate",ErrorMessage="From date should be older or equal to 'To Date' ")]
    public DateTime? ToDate {get;set;}


    public override string ToString()
    {
      return $"Person object - Person name: {PersonName}, Email: {Email}, Phone: {Phone}, Password: {Password}, Confirm Password: {ConfirmPassword}, Price: {Price}";
    }


}
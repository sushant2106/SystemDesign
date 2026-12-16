using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace ModelValidationExample.CustomValidators;


public class MinimumYearValidatorAttribute : ValidationAttribute
{
   public int MinimumYear {get;set;}=2000;

   public string DefaultErrorMessage {get;set;}="Year should be less than {0}";
   public MinimumYearValidatorAttribute()
    {
        
    }

    public MinimumYearValidatorAttribute(int minimumYear)
    {
        this.MinimumYear=minimumYear;
    }


    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // return base.IsValid(value, validationContext);

        if(value != null)
        {
            DateTime date=(DateTime)value;

            if(date.Year < MinimumYear)
            {
                // return  new ValidationResult("Minimum year allowed is 2000");

                // return new ValidationResult(string.Format(ErrorMessage,MinimumYear));

                  return new ValidationResult(string.Format(ErrorMessage ?? DefaultErrorMessage, MinimumYear));
            }
            else
            {
                return ValidationResult.Success;
            }
        }

        return null;
    }
}
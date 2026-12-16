
using System.ComponentModel.DataAnnotations;
using System.Reflection;


namespace ModelValidationExample.CustomValidators;

public class DateRangeValidatorAttribute :  ValidationAttribute
{  
   
   public string FromDate {get;set;}
   public DateRangeValidatorAttribute(string date)
    {
        FromDate=date;
    }

   protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
{
    if (value == null)
        return ValidationResult.Success;

    DateTime toDate = Convert.ToDateTime(value);

    PropertyInfo? otherProperty =validationContext.ObjectType.GetProperty(FromDate);

    if (otherProperty == null)
        return ValidationResult.Success;

    object? fromValue = otherProperty.GetValue(validationContext.ObjectInstance);

    if (fromValue == null)
        return ValidationResult.Success;

    DateTime fromDate = Convert.ToDateTime(fromValue);

    if (fromDate > toDate)
    {
        return new ValidationResult(
            ErrorMessage,
            new[]
            {
                FromDate,
                validationContext.MemberName ?? ""
            });
    }

    return ValidationResult.Success;
}
}
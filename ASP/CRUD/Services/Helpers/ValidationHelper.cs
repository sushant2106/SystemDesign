namespace Services.Helpers;
using System.ComponentModel.DataAnnotations;
public class ValidationHelper
{
    
    internal static void Modelvalidation(object obj)
    {   

         ValidationContext validationContext=new ValidationContext(obj);

        List<ValidationResult> validationResult=new List<ValidationResult>();

        bool isValid=Validator.TryValidateObject(obj,validationContext,
        validationResult,true);

        if (!isValid)
        {
            throw new ArgumentException(validationResult.FirstOrDefault()?.ErrorMessage);
        }
    }
}
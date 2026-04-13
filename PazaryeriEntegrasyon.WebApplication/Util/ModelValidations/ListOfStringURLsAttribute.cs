using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.ModelValidations
{
    public class ListOfStringURLsAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = ErrorMessageString;

            var currentValue = (List<string>)value;

            foreach(var url in currentValue)
            {
                if(!Uri.IsWellFormedUriString(url, UriKind.RelativeOrAbsolute))
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }

    }
}

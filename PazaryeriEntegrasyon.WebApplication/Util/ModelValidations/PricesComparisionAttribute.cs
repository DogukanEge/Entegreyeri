using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.ModelValidations
{
    public class PricesComparisionAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public PricesComparisionAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = ErrorMessageString;

            var salePrice = (double)value;

            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (property == null)
                throw new ArgumentException($"Property with this name: {_comparisonProperty} not found");

            var listPrice = (double?)property.GetValue(validationContext.ObjectInstance);

            if (listPrice != null)
            {
                if (salePrice > listPrice)
                    return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }

    }
}

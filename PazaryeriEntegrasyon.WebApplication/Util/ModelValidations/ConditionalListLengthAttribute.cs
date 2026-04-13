using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.ModelValidations
{
    public class ConditionalListLengthAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;
        private readonly int _minumumLength;
        private readonly int _maximumLength;

        public ConditionalListLengthAttribute(string comparisonProperty, int minumumLength, int maximumLength)
        {
            _comparisonProperty = comparisonProperty;
            _minumumLength = minumumLength;
            _maximumLength = maximumLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = ErrorMessageString;

            var currentValue = (List<string>)value;

            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (property == null)
                throw new ArgumentException($"Property with this name: {_comparisonProperty} not found");

            var comparisionPropertyValue = (bool)property.GetValue(validationContext.ObjectInstance);

            if (comparisionPropertyValue)
            {
                if (currentValue.Count() < _minumumLength)
                    return new ValidationResult(ErrorMessage);

                if (currentValue.Count() > _maximumLength)
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }

    }
}

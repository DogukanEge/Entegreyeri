using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace PazaryeriEntegrasyon.WebApplication.Util.ModelValidations
{
    public class KorgunURLAttribute : Attribute, IModelValidator
    {
        private string ErrorMessage { get; set; }

        public IEnumerable<ModelValidationResult> Validate(ModelValidationContext context)
        {
            var url = context.Model as string;

            if (url == null && url.Contains("KorgunWebService.asmx"))
            {
                return Enumerable.Empty<ModelValidationResult>();
            }

            ErrorMessage = "Hatalı URL! KorgunWebService.asmx alanı bulunamadı";

            return new List<ModelValidationResult>
            {
                new ModelValidationResult(context.ModelMetadata.PropertyName, ErrorMessage)
            };
        }

    }
}

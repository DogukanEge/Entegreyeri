using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util
{
    public static class ModelStateHelpers
    {        
        public static List<string> GetErrorListFromModelState(ModelStateDictionary modelState)
        {
            if (modelState == null)
                throw new ArgumentNullException();

            var query = from state in modelState.Values
                        from error in state.Errors
                        select error.ErrorMessage;

            var errorList = query.ToList();
            return errorList;
        }
    }
}

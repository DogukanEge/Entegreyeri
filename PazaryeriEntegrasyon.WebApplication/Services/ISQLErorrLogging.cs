using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface ISQLErorrLogging
    {
        void LogAPIError(APIError error);

        IQueryable<APIError> GetApiErrors();

        void DeleteAPIErrors(IQueryable<APIError> entities);

        void LogKorgunException(KorgunException exception);

        IQueryable<KorgunException> GetKorgunExceptions();

        void DeleteKorgunExceptions(IQueryable<KorgunException> entites);
    }
}

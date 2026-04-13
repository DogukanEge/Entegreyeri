using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class SQLErorrLogging : ISQLErorrLogging
    {
        private readonly IRepository<APIError> _apiErrorRepository;
        private readonly IRepository<KorgunException> _korgunExceptionRepository;


        public SQLErorrLogging(IRepository<APIError> apiErrorRepository,
                               IRepository<KorgunException> korgunExceptionRepository)
        {
            _apiErrorRepository = apiErrorRepository;
            _korgunExceptionRepository = korgunExceptionRepository;
        }

        public void DeleteAPIErrors(IQueryable<APIError> entities)
        {
            _apiErrorRepository.Delete(entities);
        }

        public void DeleteKorgunExceptions(IQueryable<KorgunException> entites)
        {
            _korgunExceptionRepository.Delete(entites);
        }

        public IQueryable<APIError> GetApiErrors()
        {
            return _apiErrorRepository.Table;
        }

        public IQueryable<KorgunException> GetKorgunExceptions()
        {
            return _korgunExceptionRepository.Table;
        }

        public void LogAPIError(APIError error)
        {
            if (error.Date == null)
                error.Date = DateTime.Now;

            _apiErrorRepository.Insert(error);
        }

        public void LogKorgunException(KorgunException exception)
        {
            if (exception.Date == null)
                exception.Date = DateTime.Now;

            _korgunExceptionRepository.Insert(exception);
        }

    }
}

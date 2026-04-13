using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Linq;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class ConfigurationService<T> : IConfigurationService<T> where T : BaseConfiguration
    {
        private IRepository<T> _repository;


        public ConfigurationService(IRepository<T> repository)
        {
            _repository = repository;
        }
        public void AddConfiguration(T baseConfiguration)
        {
            if (_repository.TableNoTracking.Count() >= 1)
                throw new Exception("Konfigürasyon tablosunda yalnızca tek kayıt bulunabilir");

            _repository.Insert(baseConfiguration);
        }

        public T GetConfigration()
        {
            return _repository.Table.FirstOrDefault();
        }

        public void UpdateConfiguration(T baseConfiguration)
        {
            _repository.Update(baseConfiguration);
        }
    }
}

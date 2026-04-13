using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IConfigurationService<T> where T : BaseEntity
    {
        T GetConfigration();
        void AddConfiguration(T baseConfiguration);

        void UpdateConfiguration(T baseConfiguration);
    }
}

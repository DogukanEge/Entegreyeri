using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IColumnMappingService
    {
        ColumnMapping GetMapping();

        void Insert(ColumnMapping columnMapping);

        void Update(ColumnMapping columnMapping);
    }
}

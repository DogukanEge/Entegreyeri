using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class ColumnMappingService : IColumnMappingService
    {
        private IRepository<ColumnMapping> _columnMappingRepository;

        public ColumnMappingService(IRepository<ColumnMapping> columnMappingRepository)
        {
            _columnMappingRepository = columnMappingRepository;
        }

        public ColumnMapping GetMapping()
        {
            return _columnMappingRepository.Table.SingleOrDefault();
        }

        public void Insert(ColumnMapping columnMapping)
        {
            _columnMappingRepository.Insert(columnMapping);
        }

        public void Update(ColumnMapping columnMapping)
        {
            _columnMappingRepository.Update(columnMapping);
        }
    }
}

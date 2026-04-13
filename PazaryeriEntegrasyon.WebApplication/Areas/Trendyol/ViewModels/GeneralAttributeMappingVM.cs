using PazaryeriEntegrasyon.WebApplication.DTO;
using System.Collections.Generic;
using TrendyolClient.Model;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Trendyol.ViewModels
{
    public class GeneralAttributeMappingVM
    {
        public CategoryAttributeDTO CategoryAttributeDTO { get; set; }

        public IPagedList<ProductXCodeDTO> ProductXCodeDTOs { get; set; }

        public IPagedList<ProductYCodeDTO> ProductYCodeDTOs { get; set; }
    }
}

using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Hepsiburada.ViewModels
{
    public class HepsiburadaAttributePairingsVM
    {
        public HepsiburadaAttributePairingsVM()
        {
            VariantAttributeValues = new List<HBAttributeValuesWithName>();
            AttributeValues = new List<HBAttributeValuesWithName>();
        }

        public ProductVariant ProductVariant { get; set; }

        public CategoryAttributesDTO CategoryAttributes { get; set; }

        public List<HBAttributeValuesWithName> VariantAttributeValues { get; set; }

        public List<HBAttributeValuesWithName> AttributeValues { get; set; }

        public HepsiburadaCategoryMapping HepsiburadaCategoryMapping { get; set; }
    }

    public class HBAttributeValuesWithName
    {
        public HBAttributeValuesWithName()
        {
            AttributeValues = new List<CategoryAttributeValueDTO>();
        }

        public string AttributeName { get; set; }

        public List<CategoryAttributeValueDTO> AttributeValues { get; set; }

        public bool CustomValue { get; set; }

        public string AttributeId { get; set; }

        public bool Mandatory { get; set; }

        public bool MultiValue { get; set; }
    }
}

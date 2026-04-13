using AutoMapper;
using Korgun.Model;
using System.Data;
using Korgun.Util.Helpers;

namespace Korgun.V1.Mapper
{
    internal class ProductStokMapper : Profile
    {
        public ProductStokMapper()
        {
            IMappingExpression<DataRow, ProductStok> mappingExpression;
            mappingExpression = CreateMap<DataRow, ProductStok>();
            mappingExpression.ForMember(d => d.Miktar, o => o.MapFrom(s => s["Miktar"]));
            mappingExpression.ForMember(d => d.XKod, o => o.MapFrom(s => s["XKod"]));
            mappingExpression.ForMember(d => d.YKod, o => o.MapFrom(s => s["YKod"]));
            mappingExpression.ForMember(d => d.UrunKodu, o => o.MapFrom(s => s["UrunKodu"]));
            mappingExpression.ForMember(d => d.Fiyat, o => o.MapFrom(s => s["Fiyat1"].ToString().GetValueOrDefault<double>()));
            mappingExpression.ForMember(d => d.Fiyat2, o => o.MapFrom(s => s["Fiyat2"].ToString().GetValueOrDefault<double>()));
        }
    }
}

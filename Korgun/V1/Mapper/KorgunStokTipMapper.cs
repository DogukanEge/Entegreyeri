using AutoMapper;
using Korgun.Model;
using System.Data;

namespace Korgun.V1.Mapper
{
    internal class KorgunStokTipMapper : Profile
    {
        public KorgunStokTipMapper()
        {
            IMappingExpression<DataRow, StokTip> mappingExpression;
            mappingExpression = CreateMap<DataRow, StokTip>();
            mappingExpression.ForMember(d => d.Kod, o => o.MapFrom(s => s["STOK_Tip"]));
            mappingExpression.ForMember(d => d.Tanim, o => o.MapFrom(s => s["Tanim"]));
        }
    }
}

using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Korgun.V1.Mapper
{
    internal class KorgunStokGrupMapper : Profile
    {
        public KorgunStokGrupMapper()
        {
            IMappingExpression<DataRow, StokGrup> mappingExpression;
            mappingExpression = CreateMap<DataRow, StokGrup>();
            mappingExpression.ForMember(d => d.Kod, o => o.MapFrom(s => s["S_GRP_KOD"]));
            mappingExpression.ForMember(d => d.Tanim, o => o.MapFrom(s => s["Tanim"]));
        }
    }
}

using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Korgun.V1.Mapper
{
    internal class KorgunGrupKodMapper : Profile
    {
        public KorgunGrupKodMapper()
        {
            IMappingExpression<DataRow, GrupKod> mappingExpression;
            mappingExpression = CreateMap<DataRow, GrupKod>();
            mappingExpression.ForMember(d => d.Kod, o => o.MapFrom(s => s["GRUPKOD"]));
            mappingExpression.ForMember(d => d.Tanim, o => o.MapFrom(s => s["GRUPKODTnm"]));            
        }
    }
}

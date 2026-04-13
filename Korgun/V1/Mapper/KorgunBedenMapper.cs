using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Korgun.V1.Mapper
{
    internal class KorgunBedenMapper : Profile
    {
        public KorgunBedenMapper()
        {
            IMappingExpression<DataRow, Beden> mappingExpression;
            mappingExpression = CreateMap<DataRow, Beden>();
            mappingExpression.ForMember(d => d.Kod, o => o.MapFrom(s => s["Bedkod"]));
            mappingExpression.ForMember(d => d.Tanim, o => o.MapFrom(s => s["Tanim"]));
            mappingExpression.ForMember(d => d.BedInx, o => o.MapFrom(s => s["Bedinx"]));
            mappingExpression.ForMember(d => d.BedenDeger, o => o.MapFrom(s => s["Beden"]));
        }
    }
}

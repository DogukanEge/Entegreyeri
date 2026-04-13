using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Korgun.V1.Mapper
{
    internal class KorgunUreticiMarkaMapper : Profile
    {        public KorgunUreticiMarkaMapper()
        {
            IMappingExpression<DataRow, UreticiMarka> mappingExpression;

            mappingExpression = CreateMap<DataRow, UreticiMarka>();
            mappingExpression.ForMember(d => d.Kod, o => o.MapFrom(s => s["Uretici_KOD"]));
            mappingExpression.ForMember(d => d.Marka, o => o.MapFrom(s => s["MARKA"]));
            mappingExpression.ForMember(d => d.Tanim, o => o.MapFrom(s => s["Tanim"]));
        }

    }
}

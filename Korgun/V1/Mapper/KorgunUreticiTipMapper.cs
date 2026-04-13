using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Korgun.V1.Mapper
{
    internal class KorgunUreticiTipMapper : Profile
    {
        public KorgunUreticiTipMapper()
        {
            IMappingExpression<DataRow, UreticiTip> mappingExpression;

            mappingExpression = CreateMap<DataRow, UreticiTip>(MemberList.Source);
            mappingExpression.ForMember(d => d.Kod, o => o.MapFrom(s => s["Uretici_KOD"]));
            mappingExpression.ForMember(d => d.Tanim, o => o.MapFrom(s => s["Tanim"]));
        }
    }
}

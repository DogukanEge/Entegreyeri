using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace Korgun.V1.Mapper
{
    public class KorgunStokBdnMapper : Profile
    {
        public KorgunStokBdnMapper()
        {
            IMappingExpression<DataRow, StokBdn> mappingExpression;
            mappingExpression = CreateMap<DataRow, StokBdn>();
            mappingExpression.ForMember(d => d.SKOD, o => o.MapFrom(s => s["SKOD"]));
            mappingExpression.ForMember(d => d.BedGrp, o => o.MapFrom(s => s["BedGrp"]));
            mappingExpression.ForMember(d => d.BedKod, o => o.MapFrom(s => s["BedKod"]));
            mappingExpression.ForMember(d => d.Beden, o => o.MapFrom(s => s["Beden"]));
        }

    }
}

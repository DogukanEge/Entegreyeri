using AutoMapper;
using Korgun.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Korgun.V1.Mapper
{
    internal class KorgunMusteriMapper : Profile
    {
        public KorgunMusteriMapper()
        {
            IMappingExpression<DataRow, KorgunMusteri> mappingExpression;

            mappingExpression = CreateMap<DataRow, KorgunMusteri>();
            mappingExpression.ForMember(d => d.MusteriKod, o => o.MapFrom(s => s["MKod"]));
            mappingExpression.ForMember(d => d.MName, o => o.MapFrom(s => s["MName"]));
            mappingExpression.ForMember(d => d.MedDur, o => o.MapFrom(s => s["MedDur"]));
            mappingExpression.ForMember(d => d.PostaKod, o => o.MapFrom(s => s["PKod"]));
            mappingExpression.ForMember(d => d.Sehir, o => o.MapFrom(s => s["Sehir"]));
            mappingExpression.ForMember(d => d.Telefon1, o => o.MapFrom(s => s["Tel1"]));
            mappingExpression.ForMember(d => d.Telefon2, o => o.MapFrom(s => s["Tel2"]));
            mappingExpression.ForMember(d => d.Telefon3, o => o.MapFrom(s => s["Tel3"]));
            mappingExpression.ForMember(d => d.AddressLine1, o => o.MapFrom(s => s["Adr1"]));
            mappingExpression.ForMember(d => d.AddressLine2, o => o.MapFrom(s => s["Adr2"]));
            mappingExpression.ForMember(d => d.Cinsiyet, o => o.MapFrom(s => s["Cinsiyeti"]));
            mappingExpression.ForMember(d => d.MuhKod, o => o.MapFrom(s => s["MuhKod"]));
            mappingExpression.ForMember(d => d.EMail, o => o.MapFrom(s => s["eMail"]));
            mappingExpression.ForMember(d => d.TCKimlikNo, o => o.MapFrom(s => s["TCKimlikNo"]));
            mappingExpression.ForMember(d => d.DogumTarihi, o => o.MapFrom(s => s["DogTar"]));
        }
    }
}

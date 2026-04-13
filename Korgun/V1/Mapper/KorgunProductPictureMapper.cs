using AutoMapper;
using Korgun.Model;
using System.Data;

namespace Korgun.V1.Mapper
{
    internal class KorgunProductPictureMapper : Profile
    {
        public KorgunProductPictureMapper()
        {
            IMappingExpression<DataRow, KorgunProductPicture> mappingExpression;

            mappingExpression = CreateMap<DataRow, KorgunProductPicture>();
            mappingExpression.ForMember(d => d.skod, o => o.MapFrom(s => s["skod"]));
            mappingExpression.ForMember(d => d.xkod, o => o.MapFrom(s => s["xkod"]));
            mappingExpression.ForMember(d => d.xkodTanim, o => o.MapFrom(s => s["xkodTanim"]));
            mappingExpression.ForMember(d => d.ykod, o => o.MapFrom(s => s["ykod"]));
            mappingExpression.ForMember(d => d.PictureURL, o => o.MapFrom(s => s["Picture"]));
            mappingExpression.ForMember(d => d.ykodTanim, o => o.MapFrom(s => s["ykodTanim"]));
        }
    }
}
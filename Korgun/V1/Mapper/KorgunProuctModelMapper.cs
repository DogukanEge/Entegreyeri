using AutoMapper;
using Korgun.Model;
using Korgun.Util.Helpers;
using System;
using System.Data;

namespace Korgun.V1
{
    internal class KorgunProductModelMapper : Profile
    {
        public KorgunProductModelMapper()
        {
            IMappingExpression<DataRow, KorgunProduct> mappingExpression;
            mappingExpression = CreateMap<DataRow, KorgunProduct>();
            mappingExpression.ForMember(d => d.UrunKodu, o => o.MapFrom(s => s["UrunKodu"]));
            mappingExpression.ForMember(d => d.Notu, o => o.MapFrom(s => s["notu"]));
            mappingExpression.ForMember(d => d.UrunTanim, o => o.MapFrom(s => s["UrunTanim"]));
            mappingExpression.ForMember(d => d.XTanim, o => o.MapFrom(s => s["XTanim"]));
            mappingExpression.ForMember(d => d.XOzkod1, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod1") ? s["XOzkod1"] : ""));
            mappingExpression.ForMember(d => d.XOzkod2, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod2") ? s["XOzkod2"] : ""));
            mappingExpression.ForMember(d => d.XOzkod3, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod3") ? s["XOzkod3"] : ""));
            mappingExpression.ForMember(d => d.XOzkod4, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod4") ? s["XOzkod4"] : ""));
            mappingExpression.ForMember(d => d.XOzkod5, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod5") ? s["XOzkod5"] : ""));
            mappingExpression.ForMember(d => d.XOzkod6, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod6") ? s["XOzkod6"] : ""));
            mappingExpression.ForMember(d => d.XOzkod7, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod7") ? s["XOzkod7"] : ""));
            mappingExpression.ForMember(d => d.XOzkod8, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod8") ? s["XOzkod8"] : ""));
            mappingExpression.ForMember(d => d.XOzkod9, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod9") ? s["XOzkod9"] : ""));
            mappingExpression.ForMember(d => d.XOzkod10, o => o.MapFrom(s => s.Table.Columns.Contains("XOzkod10") ? s["XOzkod10"] : ""));
            mappingExpression.ForMember(d => d.YTanim, o => o.MapFrom(s => s["YTanim"]));
            mappingExpression.ForMember(d => d.XKod, o => o.MapFrom(s => s["XKod"].ToString().GetValueOrNull<int>()));
            mappingExpression.ForMember(d => d.YKod, o => o.MapFrom(s => s["YKod"].ToString().GetValueOrNull<int>()));
            mappingExpression.ForMember(d => d.ParaCinsi, o => o.MapFrom(s => s.Table.Columns.Contains("ParaCinsi") ? s["Paracinsi"] : ""));
            mappingExpression.ForMember(d => d.Miktar, o => o.MapFrom(s => s["Miktar"].ToString()));
            mappingExpression.ForMember(d => d.UrunResmi, o => o.MapFrom(s => s["UrunResmi"]));
            mappingExpression.ForMember(d => d.Fiyat1, o => o.MapFrom(s => s["Fiyat1"].ToString().GetValueOrDefault<double>()));
            mappingExpression.ForMember(d => d.Fiyat2, o => o.MapFrom(s => s["Fiyat2"].ToString().GetValueOrNull<double>()));
            mappingExpression.ForMember(d => d.Fiyat3, o => o.MapFrom(s => s["Fiyat3"].ToString().GetValueOrNull<double>()));
            mappingExpression.ForMember(d => d.Fiyat4, o => o.MapFrom(s => s["Fiyat4"].ToString().GetValueOrNull<double>()));
            mappingExpression.ForMember(d => d.Fiyat5, o => o.MapFrom(s => s["Fiyat5"].ToString().GetValueOrNull<double>()));
            mappingExpression.ForMember(d => d.Fiyat6, o => o.MapFrom(s => s["Fiyat6"].ToString().GetValueOrNull<double>()));
            mappingExpression.ForMember(d => d.KdvOran, o => o.MapFrom(s => s["KdvOran"].ToString().GetValueOrNull<decimal>()));
            mappingExpression.ForMember(d => d.BedGrp, o => o.MapFrom(s => s["BedGrp"]));
            mappingExpression.ForMember(d => d.StokTip, o => o.MapFrom(s => s["StokTip"]));
            mappingExpression.ForMember(d => d.StokTipTnm, o => o.MapFrom(s => s["StokTipTnm"]));
            mappingExpression.ForMember(d => d.Birim, o => o.MapFrom(s => s["Birim"]));
            mappingExpression.ForMember(d => d.GRUPKOD, o => o.MapFrom(s => s["GRUPKOD"]));
            mappingExpression.ForMember(d => d.GRUPKODTnm, o => o.MapFrom(s => s["GRUPKODTnm"]));
            mappingExpression.ForMember(d => d.CinsKod, o => o.MapFrom(s => s["CinsKod"]));
            mappingExpression.ForMember(d => d.CinsKodTnm, o => o.MapFrom(s => s["CinsKodTnm"]));
            mappingExpression.ForMember(d => d.UreticiKodu, o => o.MapFrom(s => s["UreticiKodu"]));
            mappingExpression.ForMember(d => d.UreticiKoduTnm, o => o.MapFrom(s => s["UreticiKoduTnm"]));
            mappingExpression.ForMember(d => d.UMarka, o => o.MapFrom(s => s["UMarka"]));
            mappingExpression.ForMember(d => d.UMarkaTnm, o => o.MapFrom(s => s["UMarkaTnm"]));
            mappingExpression.ForMember(d => d.Reyon, o => o.MapFrom(s => s["Reyon"]));
            mappingExpression.ForMember(d => d.ReyonTnm, o => o.MapFrom(s => s["ReyonTnm"]));
            mappingExpression.ForMember(d => d.Barcode, o => o.MapFrom(s => s["Barcode"]));
            mappingExpression.ForMember(d => d.OzKod1, o => o.MapFrom(s => s["OzKod1"]));
            mappingExpression.ForMember(d => d.OzKod2, o => o.MapFrom(s => s["OzKod2"]));
            mappingExpression.ForMember(d => d.OzKod3, o => o.MapFrom(s => s["OzKod3"]));
            mappingExpression.ForMember(d => d.OzKod4, o => o.MapFrom(s => s["OzKod4"]));
            mappingExpression.ForMember(d => d.OzKod5, o => o.MapFrom(s => s["OzKod5"]));
            mappingExpression.ForMember(d => d.OzKod6, o => o.MapFrom(s => s["OzKod6"]));
            mappingExpression.ForMember(d => d.OzKod7, o => o.MapFrom(s => s["OzKod7"]));
            mappingExpression.ForMember(d => d.OzKod8, o => o.MapFrom(s => s["OzKod8"]));
            mappingExpression.ForMember(d => d.OzKod9, o => o.MapFrom(s => s["OzKod9"]));
            mappingExpression.ForMember(d => d.OzKod10, o => o.MapFrom(s => s["OzKod10"]));
            mappingExpression.ForMember(d => d.OzKod11, o => o.MapFrom(s => s["OzKod11"]));
            mappingExpression.ForMember(d => d.OzKod12, o => o.MapFrom(s => s["OzKod12"]));
            mappingExpression.ForMember(d => d.OzKod13, o => o.MapFrom(s => s["OzKod13"]));
            mappingExpression.ForMember(d => d.OzKod14, o => o.MapFrom(s => s["OzKod14"]));
            mappingExpression.ForMember(d => d.OzKod15, o => o.MapFrom(s => s["OzKod15"]));
            mappingExpression.ForMember(d => d.OzKod16, o => o.MapFrom(s => s["OzKod16"]));
            mappingExpression.ForMember(d => d.OzKod17, o => o.MapFrom(s => s["OzKod17"]));
            mappingExpression.ForMember(d => d.OzKod18, o => o.MapFrom(s => s["OzKod18"]));
            mappingExpression.ForMember(d => d.OzKod19, o => o.MapFrom(s => s["OzKod19"]));
            mappingExpression.ForMember(d => d.OzKod20, o => o.MapFrom(s => s["OzKod20"]));
            mappingExpression.ForMember(d => d.AnaUrunResmi, o => o.MapFrom(s => s["AnaUrunResmi"]));
            mappingExpression.ForMember(d => d.updDT, o => o.MapFrom(s => s["updDT"].ToString().GetValueOrNull<DateTime>()));
        }
    }
}
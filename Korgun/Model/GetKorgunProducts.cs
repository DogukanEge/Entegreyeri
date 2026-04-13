namespace Korgun.Model
{
    /// <summary>
    /// Ürünlerin çekilmesi ve filtrelenmesi için kullanılır.
    /// Location alanı boş bırakılamaz.
    /// </summary>
    public class GetKorgunProductRequest
    {
        public string tar1 { get; set; }
        public string tar2 { get; set; }
        public string skod1 { get; set; }
        public string skod2 { get; set; }
        public string FiyTip1 { get; set; }
        public string FiyTip2 { get; set; }
        public string FiyTip3 { get; set; }
        public string FiyTip4 { get; set; }
        public string FiyTip5 { get; set; }
        public string ParaCinsi { get; set; }

        /// <summary>
        /// Default value "ALL"
        /// </summary>
        public string Option { get; set; } = "ALL";

        /// <summary>
        /// Default value "1"
        /// </summary>
        public string TarOption { get; set; } = "1";

        public string Barcode { get; set; }
        public string st_ozelkod1 { get; set; }
        public string st_ozelkod2 { get; set; }
        public string st_ozelkod3 { get; set; }
        public string st_ozelkod4 { get; set; }
        public string st_ozelkod5 { get; set; }
        public string st_ozelkod6 { get; set; }
        public string st_ozelkod7 { get; set; }
        public string st_ozelkod8 { get; set; }
        public string st_ozelkod9 { get; set; }
        public string st_ozelkod10 { get; set; }
        public string st_ozelkod11 { get; set; }
        public string st_ozelkod12 { get; set; }
        public string st_ozelkod13 { get; set; }
        public string st_ozelkod14 { get; set; }
        public string st_ozelkod15 { get; set; }
        public string st_ozelkod16 { get; set; }
        public string st_ozelkod17 { get; set; }
        public string st_ozelkod18 { get; set; }
        public string st_ozelkod19 { get; set; }
        public string st_ozelkod20 { get; set; }
        public string st_stoktip { get; set; }
        public string st_grupkod { get; set; }
        public string Location { get; set; }
    }
}
namespace Korgun.Model
{
    public class KorgunProductPicture
    {
        public string skod { get; set; }
        public int xkod { get; set; }
        public string xkodTanim { get; set; }
        public int ykod { get; set; }
        public string ykodTanim { get; set; }
        public string aciklama { get; set; }
        public string PictureURL { get; set; }
        public byte[] Picture { get; set; }
    }
}
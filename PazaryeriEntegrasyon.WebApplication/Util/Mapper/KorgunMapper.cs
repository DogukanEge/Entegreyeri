using Korgun.Model;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.Mapper
{
    public static class KorgunMapper
    {
        public static Brand MapUreticiMarkaToBrand(UreticiMarka ureticiMarka)
        {
            if (ureticiMarka == null)
                throw new ArgumentNullException();

            return new Brand()
            {
                Name = ureticiMarka.Tanim
            };
        }

        public static Brand MapUreticiTipToBrand(UreticiTip ureticiTip)
        {
            if (ureticiTip == null)
                throw new ArgumentNullException();

            return new Brand()
            {
                Name = ureticiTip.Tanim
            };
        }

        public static Category MapStokTipToCategory(StokTip stokTip)
        {
            if (stokTip == null)
                throw new ArgumentNullException();

            return new Category()
            {
                Name = stokTip.Tanim,
                KorgunKod = stokTip.Kod
            };
        }

        public static Category MapGrupKodToCategory(GrupKod stokGrup)
        {
            if (stokGrup == null)
                throw new ArgumentNullException();

            return new Category()
            {
                Name = stokGrup.Tanim,
                KorgunKod = stokGrup.Kod
            };
        }

        public static Category MapStokGrupToCategory(StokGrup stokGrup)
        {
            if (stokGrup == null)
                throw new ArgumentNullException();

            return new Category()
            {
                Name = stokGrup.Tanim,
                KorgunKod = stokGrup.Kod
            };
        }
    }
}

using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util
{
    public static class IntegrationHelper
    {
        public static bool ShouldPublishProduct(ProductVariant variant, KorgunOzelKod columnToCheck, string flagValue)
        {
            if (variant == null)
                throw new ArgumentNullException();

            if(columnToCheck == KorgunOzelKod.OzelKod1)
            {
                if (variant.OzKod1.Trim() == flagValue.Trim())
                    return true;
                return false;
            }

            else if (columnToCheck == KorgunOzelKod.OzelKod2)
            {
                if (variant.OzKod2.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod3)
            {
                if (variant.OzKod3.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod4)
            {
                if (variant.OzKod4.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod5)
            {
                if (variant.OzKod5.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod6)
            {
                if (variant.OzKod6.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod7)
            {
                if (variant.OzKod7.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod8)
            {
                if (variant.OzKod8.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod9)
            {
                if (variant.OzKod9.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod10)
            {
                if (variant.OzKod10.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod11)
            {
                if (variant.OzKod11.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod12)
            {
                if (variant.OzKod12.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod13)
            {
                if (variant.OzKod13.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod14)
            {
                if (variant.OzKod14.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod15)
            {
                if (variant.OzKod15.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod16)
            {
                if (variant.OzKod16.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod17)
            {
                if (variant.OzKod17.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod18)
            {
                if (variant.OzKod18.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod19)
            {
                if (variant.OzKod19.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            else if (columnToCheck == KorgunOzelKod.OzelKod20)
            {
                if (variant.OzKod20.Trim() == flagValue.Trim())
                    return true;
                return false;

            }

            return false;
        }
    }
}

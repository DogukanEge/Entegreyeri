using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.DTO;
using PazaryeriEntegrasyon.WebApplication.Models;

namespace PazaryeriEntegrasyon.WebApplication.Util.Mapper
{
    public static class DerivedProductHelper
    {
        public static int CalculateStockQuantityForGeneratedProduct(int baseQuantity, int pieceCount)
        {
            if (pieceCount <= 0)
                return 0;

            return baseQuantity / pieceCount;
        }


        public static ProductVariant MapDTOToVariant(DerivedProductDTO source, ProductVariant derivedFrom)
        {
            if (source == null || derivedFrom == null)
                throw new ArgumentNullException();

            ProductVariant generatedProduct = new ProductVariant();

            //barkod
            if (source.GenerateBarcode)
            {
                generatedProduct.Barcode = StringHelper.GenerateNCharacterBarcode(10);
            }
            else
            {
                generatedProduct.Barcode = source.Barcode;
            }

            //resimler
            if (source.UseCustomPictures)
            {
                if (source.Pictures.Count() == 0)
                    throw new ApplicationException("Ürün resmi girilmemiş");

                generatedProduct.ProductPictures = new List<ProductVariantPicture>();

                source.Pictures.ForEach((pic) =>
                {
                    generatedProduct.ProductPictures.Add(new ProductVariantPicture()
                    {
                        URL = pic
                    });
                });
            }
            else
            {
                generatedProduct.ProductPictures = new List<ProductVariantPicture>();

                foreach (var item in derivedFrom.ProductPictures)
                {
                    generatedProduct.ProductPictures.Add(new ProductVariantPicture()
                    {
                        URL = item.URL
                    });
                }
            }

            //fiyatlar
            if(source.ListPrice == null || source.ListPrice == 0)
            {
                generatedProduct.Price = source.SalePrice;
                generatedProduct.Price2 = 0;
            }
            else
            {
                generatedProduct.Price = (double)source.ListPrice;
                generatedProduct.Price2 = source.SalePrice;
            }

            //genel attributelar
            generatedProduct.ParentProductId = derivedFrom.ParentProductId;
            generatedProduct.DerivedFromVariantId = derivedFrom.Id;
            generatedProduct.XKod = derivedFrom.XKod;
            generatedProduct.XTanim = derivedFrom.XTanim;
            generatedProduct.YKod = derivedFrom.YKod;
            generatedProduct.YTanim = derivedFrom.YTanim;
            generatedProduct.GeneratedName = source.Name;
            generatedProduct.Description = source.Description;
            generatedProduct.GeneratedPieceCount = source.PieceCount;
            generatedProduct.StockQuantity = CalculateStockQuantityForGeneratedProduct(derivedFrom.StockQuantity, source.PieceCount);
            generatedProduct.OzKod1 = derivedFrom.OzKod1;
            generatedProduct.OzKod2 = derivedFrom.OzKod2;
            generatedProduct.OzKod3 = derivedFrom.OzKod3;
            generatedProduct.OzKod4 = derivedFrom.OzKod4;
            generatedProduct.OzKod5 = derivedFrom.OzKod5;
            generatedProduct.OzKod6 = derivedFrom.OzKod6;
            generatedProduct.OzKod7 = derivedFrom.OzKod7;
            generatedProduct.OzKod8 = derivedFrom.OzKod8;
            generatedProduct.OzKod9 = derivedFrom.OzKod9;
            generatedProduct.OzKod10 = derivedFrom.OzKod10;
            generatedProduct.OzKod11 = derivedFrom.OzKod11;
            generatedProduct.OzKod12 = derivedFrom.OzKod12;
            generatedProduct.OzKod13 = derivedFrom.OzKod13;
            generatedProduct.OzKod14 = derivedFrom.OzKod14;
            generatedProduct.OzKod15 = derivedFrom.OzKod15;
            generatedProduct.OzKod16 = derivedFrom.OzKod16;
            generatedProduct.OzKod17 = derivedFrom.OzKod17;
            generatedProduct.OzKod18 = derivedFrom.OzKod18;
            generatedProduct.OzKod19 = derivedFrom.OzKod19;
            generatedProduct.OzKod20 = derivedFrom.OzKod20;
            generatedProduct.ProductType = (int)ProductType.Derived;
            return generatedProduct;
        }
    }
}

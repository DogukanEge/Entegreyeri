using NUnit.Framework;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;

namespace Pazaryeri.Test
{
    public class HBHelperTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        [TestCase("")]
        [TestCase(null)]
        public void Decode_sku_should_throw_exception_when_invalid_value(string value)
        {
            Assert.Throws<ArgumentNullException>(() => HepsiburadaHelper.DecodeSKU(value, out string xkod, out string ykod));
        }
        
        [TestCase("AB-CDY-X12-Y14", "AB-CDY", "12", "14")]
        [TestCase("AB-CDY--X12-Y14", "AB-CDY-", "12", "14")]
        [TestCase("AB-CDX--X12-Y14", "AB-CDX-", "12", "14")]
        [TestCase("AB-CDX--X12-YY14", "AB-CDX-", "12", "Y14")]
        [TestCase("ABC-DY--Y14", "ABC-DY-", "", "14")]
        [TestCase("ABC-DY--Y-Y14", "ABC-DY--Y", "", "14")]
        [TestCase("ABCD--Y-X14", "ABCD--Y", "14", "")]
        [TestCase("ABCD--X-X14", "ABCD--X", "14", "")]
        [TestCase("ABCD-Y", "ABCD-Y", "", "")]
        [TestCase("ABCD-X", "ABCD-X", "", "")]
        [TestCase("ABCD-X", "ABCD-X", "", "")]
        [TestCase("ABCD-Y", "ABCD-Y", "", "")]
        [TestCase("007 VISON 0187-)-Y14", "007 VISON 0187-)", "", "14")]
        public void Decode_sku_expected_results(string value, string expectedResult, string expectedX, string expectedY)
        {
            var decodedSku = HepsiburadaHelper.DecodeSKU(value, out string xkod, out string ykod);
            TestContext.Out.WriteLine($"x: {xkod}, y: {ykod}, sku: {decodedSku}");
            Assert.IsTrue(expectedResult == decodedSku && xkod == expectedX && ykod == expectedY);
        }

        [TestCase("SKU-1", "SKU-1-Y15", "", "15")]
        [TestCase("SKU-1-", "SKU-1--Y15", "", "15")]
        [TestCase("SKU-1", "SKU-1-X14-Y15", "14", "15")]
        [TestCase("SKU-1", "SKU-1-XX14-YY15", "X14", "Y15")]
        [TestCase("SKU-1", "SKU-1-XY14-YX15", "Y14", "X15")]
        [TestCase("skui-1", "SKUI-1-XY14-YX15", "Y14", "X15")]
        [TestCase("skuið-1", "SKUG-1-XY14-YX15", "Y14", "X15")]
        public void EncodeSKU_expected_results(string sku, string expectedResult, string xkod, string ykod)
        {
            ProductVariant variant = new ProductVariant()
            {
                ParentProduct = new Product()
                {
                    SKU = sku
                },
                XKod = xkod,
                YKod = ykod
            };

            var encodedSku = HepsiburadaHelper.EncodeSKU(variant);

            Assert.AreEqual(expectedResult, encodedSku);

        }
    }
}
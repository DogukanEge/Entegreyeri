using NUnit.Framework;
using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pazaryeri.Test
{
    public class UtilTests
    {
        [TestCase(7,true)]
        [TestCase(7,false)]
        public void Should_generate_barcode(int length, bool useCharacters)
        {
            var generatedBarcode = StringHelper.GenerateNCharacterBarcode(length, useCharacters);

            Assert.AreEqual(length, generatedBarcode.Length);
        }

        [TestCase]
        public void Should_throw_exception_when_length_is_lower_than_one()
        {
            Assert.Throws<Exception>(() => StringHelper.GenerateNCharacterBarcode(1, false));
        }


        [TestCase("http://5.11.136.131:2019/milaresim/tyt1813.jpeg")]
        [TestCase("5.11.136.131:2019/milaresim/tyt1813.jpeg")]
        [TestCase("https://stackoverflow.com/questions/13062414/how-can-i-remove-the-part-http-from-a-string")]
        [TestCase("https://cdn.dsmcdn.com/assets/product/media/images/20191121/14/707952/59375344/1/1_org_zoom.jpg")]
        [TestCase("cdn.dsmcdn.com/assets/product/media/images/20191121/14/707952/59375344/1/1_org_zoom.jpg")]
        public void Should_validate_as_url(string input)
        {
            var result = StringHelper.IsValidURL(input);

            Assert.IsTrue(result);
        }

        [TestCase("tyt1813.jpeg")]
        [TestCase("qweqwe")]
        [TestCase("http://www")]
        [TestCase("http://www.")]
        [TestCase("http://TTT")]
        public void Should_not_validate_as_url(string input)
        {
            var result = StringHelper.IsValidURL(input);

            Assert.IsFalse(result);

        }
    }
}

using NUnit.Framework;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pazaryeri.Test
{
    public class DerivedProductHelperTests
    {
        [TestCase(1, 1, 1)]
        [TestCase(5, 4, 1)]
        [TestCase(0, 1, 0)]
        [TestCase(12, 4, 3)]
        [TestCase(500, 101, 4)]
        [TestCase(0, 10, 0)]
        [TestCase(-3, 10, 0)]
        public void Should_calculate_stock_by_piece_count(int baseQuantity, int pieceCount, int expectedResult)
        {
            Assert.AreEqual(expectedResult, DerivedProductHelper.CalculateStockQuantityForGeneratedProduct(baseQuantity, pieceCount));
        }
    }
}

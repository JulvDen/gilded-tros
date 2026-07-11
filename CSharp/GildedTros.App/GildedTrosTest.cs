using System.Collections.Generic;
using Xunit;

namespace GildedTros.App
{
    public class GildedTrosTest
    {
        private static Item UpdateSingleItem(Item item)
        {
            IList<Item> items = new List<Item> { item };
            new GildedTros(items).UpdateQuality();
            return items[0];
        }

        [Fact]
        public void NormalItem_DegradesQualityByOne_BeforeSellByDate()
        {
            var item = UpdateSingleItem(new Item { Name = "Ring of Cleansening Code", SellIn = 10, Quality = 20 });

            Assert.Equal(9, item.SellIn);
            Assert.Equal(19, item.Quality);
        }

        [Fact]
        public void NormalItem_DegradesQualityByTwo_AfterSellByDate()
        {
            var item = UpdateSingleItem(new Item { Name = "Elixir of the SOLID", SellIn = 0, Quality = 10 });

            Assert.Equal(-1, item.SellIn);
            Assert.Equal(8, item.Quality);
        }

        [Fact]
        public void NormalItem_QualityNeverNegative()
        {
            var item = UpdateSingleItem(new Item { Name = "Elixir of the SOLID", SellIn = 5, Quality = 0 });

            Assert.Equal(0, item.Quality);
        }

        [Fact]
        public void GoodWine_IncreasesQualityByOne_BeforeSellByDate()
        {
            var item = UpdateSingleItem(new Item { Name = "Good Wine", SellIn = 5, Quality = 10 });

            Assert.Equal(4, item.SellIn);
            Assert.Equal(11, item.Quality);
        }

        [Fact]
        public void GoodWine_IncreasesQualityByTwo_AfterSellByDate()
        {
            var item = UpdateSingleItem(new Item { Name = "Good Wine", SellIn = 0, Quality = 10 });

            Assert.Equal(-1, item.SellIn);
            Assert.Equal(12, item.Quality);
        }

        [Fact]
        public void GoodWine_QualityNeverExceedsFifty()
        {
            var item = UpdateSingleItem(new Item { Name = "Good Wine", SellIn = 5, Quality = 50 });

            Assert.Equal(50, item.Quality);
        }

        [Fact]
        public void LegendaryItem_NeverChangesQualityOrSellIn()
        {
            var item = UpdateSingleItem(new Item { Name = "B-DAWG Keychain", SellIn = -5, Quality = 80 });

            Assert.Equal(-5, item.SellIn);
            Assert.Equal(80, item.Quality);
        }

        [Fact]
        public void BackstagePasses_IncreasesQualityByOne_WhenMoreThanTenDaysLeft()
        {
            var item = UpdateSingleItem(new Item { Name = "Backstage passes for Re:factor", SellIn = 15, Quality = 20 });

            Assert.Equal(14, item.SellIn);
            Assert.Equal(21, item.Quality);
        }

        [Fact]
        public void BackstagePasses_IncreasesQualityByTwo_WhenTenDaysOrLess()
        {
            var item = UpdateSingleItem(new Item { Name = "Backstage passes for Re:factor", SellIn = 10, Quality = 20 });

            Assert.Equal(9, item.SellIn);
            Assert.Equal(22, item.Quality);
        }

        [Fact]
        public void BackstagePasses_IncreasesQualityByThree_WhenFiveDaysOrLess()
        {
            var item = UpdateSingleItem(new Item { Name = "Backstage passes for HAXX", SellIn = 5, Quality = 20 });

            Assert.Equal(4, item.SellIn);
            Assert.Equal(23, item.Quality);
        }

        [Fact]
        public void BackstagePasses_QualityNeverExceedsFifty()
        {
            var item = UpdateSingleItem(new Item { Name = "Backstage passes for HAXX", SellIn = 5, Quality = 49 });

            Assert.Equal(50, item.Quality);
        }

        [Fact]
        public void BackstagePasses_DropsToZero_AfterConcert()
        {
            var item = UpdateSingleItem(new Item { Name = "Backstage passes for Re:factor", SellIn = 0, Quality = 40 });

            Assert.Equal(-1, item.SellIn);
            Assert.Equal(0, item.Quality);
        }

        [Theory]
        [InlineData("Duplicate Code")]
        [InlineData("Long Methods")]
        [InlineData("Ugly Variable Names")]
        public void SmellyItem_DegradesQualityByTwo_BeforeSellByDate(string name)
        {
            var item = UpdateSingleItem(new Item { Name = name, SellIn = 10, Quality = 20 });

            Assert.Equal(9, item.SellIn);
            Assert.Equal(18, item.Quality);
        }

        [Theory]
        [InlineData("Duplicate Code")]
        [InlineData("Long Methods")]
        [InlineData("Ugly Variable Names")]
        public void SmellyItem_DegradesQualityByFour_AfterSellByDate(string name)
        {
            var item = UpdateSingleItem(new Item { Name = name, SellIn = 0, Quality = 10 });

            Assert.Equal(-1, item.SellIn);
            Assert.Equal(6, item.Quality);
        }

        [Fact]
        public void SmellyItem_QualityNeverNegative()
        {
            var item = UpdateSingleItem(new Item { Name = "Duplicate Code", SellIn = 5, Quality = 1 });

            Assert.Equal(0, item.Quality);
        }
    }
}

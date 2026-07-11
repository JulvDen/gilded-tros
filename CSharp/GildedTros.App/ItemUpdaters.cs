namespace GildedTros.App
{
    internal interface IItemUpdater
    {
        void Update(Item item);
    }

    internal sealed class NormalItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            DecreaseQuality(item);
            item.SellIn--;
            if (item.SellIn < 0)
            {
                DecreaseQuality(item);
            }
        }

        private static void DecreaseQuality(Item item)
        {
            if (item.Quality > 0)
            {
                item.Quality--;
            }
        }
    }

    internal sealed class LegendaryItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
        }
    }

    internal sealed class GoodWineUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            IncreaseQuality(item);
            item.SellIn--;
            if (item.SellIn < 0)
            {
                IncreaseQuality(item);
            }
        }

        private static void IncreaseQuality(Item item)
        {
            if (item.Quality < 50)
            {
                item.Quality++;
            }
        }
    }

    internal sealed class BackstagePassUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            IncreaseQuality(item);
            if (item.SellIn < 11)
            {
                IncreaseQuality(item);
            }
            if (item.SellIn < 6)
            {
                IncreaseQuality(item);
            }

            item.SellIn--;

            if (item.SellIn < 0)
            {
                item.Quality = 0;
            }
        }

        private static void IncreaseQuality(Item item)
        {
            if (item.Quality < 50)
            {
                item.Quality++;
            }
        }
    }
}

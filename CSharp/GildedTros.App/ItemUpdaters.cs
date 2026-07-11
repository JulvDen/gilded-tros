namespace GildedTros.App
{
    internal interface IItemUpdater
    {
        void Update(Item item);
    }

    internal static class ItemQuality
    {
        public const int MinQuality = 0;
        public const int MaxQuality = 50;

        public static void Increase(Item item)
        {
            if (item.Quality < MaxQuality)
            {
                item.Quality++;
            }
        }

        public static void Decrease(Item item)
        {
            if (item.Quality > MinQuality)
            {
                item.Quality--;
            }
        }
    }

    internal sealed class NormalItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            ItemQuality.Decrease(item);
            item.SellIn--;
            if (item.SellIn < 0)
            {
                ItemQuality.Decrease(item);
            }
        }
    }

    internal sealed class SmellyItemUpdater : IItemUpdater
    {
        public void Update(Item item)
        {
            ItemQuality.Decrease(item);
            ItemQuality.Decrease(item);
            item.SellIn--;
            if (item.SellIn < 0)
            {
                ItemQuality.Decrease(item);
                ItemQuality.Decrease(item);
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
            ItemQuality.Increase(item);
            item.SellIn--;
            if (item.SellIn < 0)
            {
                ItemQuality.Increase(item);
            }
        }
    }

    internal sealed class BackstagePassUpdater : IItemUpdater
    {
        private const int TenDaysOrLessThreshold = 11;
        private const int FiveDaysOrLessThreshold = 6;

        public void Update(Item item)
        {
            ItemQuality.Increase(item);
            if (item.SellIn < TenDaysOrLessThreshold)
            {
                ItemQuality.Increase(item);
            }
            if (item.SellIn < FiveDaysOrLessThreshold)
            {
                ItemQuality.Increase(item);
            }

            item.SellIn--;

            if (item.SellIn < 0)
            {
                item.Quality = 0;
            }
        }
    }
}

using System.Collections.Generic;

namespace GildedTros.App
{
    public class GildedTros
    {
        private static readonly IItemUpdater Normal = new NormalItemUpdater();
        private static readonly IItemUpdater Smelly = new SmellyItemUpdater();
        private static readonly IItemUpdater Legendary = new LegendaryItemUpdater();
        private static readonly IItemUpdater GoodWine = new GoodWineUpdater();
        private static readonly IItemUpdater BackstagePass = new BackstagePassUpdater();

        IList<Item> Items;
        public GildedTros(IList<Item> Items)
        {
            this.Items = Items;
        }

        public void UpdateQuality()
        {
            foreach (var item in Items)
            {
                GetUpdater(item).Update(item);
            }
        }

        private static IItemUpdater GetUpdater(Item item)
        {
            switch (item.Name)
            {
                case "B-DAWG Keychain":
                    return Legendary;
                case "Good Wine":
                    return GoodWine;
                case "Backstage passes for Re:factor":
                case "Backstage passes for HAXX":
                    return BackstagePass;
                case "Duplicate Code":
                case "Long Methods":
                case "Ugly Variable Names":
                    return Smelly;
                default:
                    return Normal;
            }
        }
    }
}

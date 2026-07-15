namespace GildedTros.App;

public class GildedTros(IList<Item> items)
{
    private static readonly IItemUpdater Normal = new NormalItemUpdater();
    private static readonly IItemUpdater Smelly = new SmellyItemUpdater();
    private static readonly IItemUpdater Legendary = new LegendaryItemUpdater();
    private static readonly IItemUpdater GoodWine = new GoodWineUpdater();
    private static readonly IItemUpdater BackstagePass = new BackstagePassUpdater();

    public void UpdateQuality()
    {
        foreach (var item in items)
        {
            GetUpdater(item).Update(item);
        }
    }

    private static IItemUpdater GetUpdater(Item item) => item.Name switch
    {
        "B-DAWG Keychain" => Legendary,
        "Good Wine" => GoodWine,
        "Backstage passes for Re:factor" or "Backstage passes for HAXX" => BackstagePass,
        "Duplicate Code" or "Long Methods" or "Ugly Variable Names" => Smelly,
        _ => Normal,
    };
}

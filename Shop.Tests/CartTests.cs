namespace Shop.Tests;

public class CartTests
{
    [Fact]
    public void Total_is_sum_of_prices()
    {
        var catalog = new CatalogService(null!);
        catalog.Buy(new Item("Меч", 500));
        catalog.Buy(new Item("Зелье", 50));
        Assert.Equal(550, catalog.Total);
    }
}
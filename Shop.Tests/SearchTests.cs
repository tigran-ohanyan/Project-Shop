using Microsoft.EntityFrameworkCore;

namespace Shop.Tests;

public class SearchTests
{
    static CatalogService Catalog()
    {
        var options = new DbContextOptionsBuilder<ShopDb>();
        options.UseShopDb($"DataSource={Path.GetTempFileName()}");
        var db = new ShopDb(options.Options);
        db.Database.EnsureCreated();
        return new CatalogService(db);
    }

    [Theory]
    [InlineData("Меч")]
    [InlineData("меч")]
    [InlineData("МЕЧ")]
    public void Finds_sword_in_any_case(string query) =>
        Assert.Equal(["Меч"], Catalog().Search(query).Select(i => i.Name));
}
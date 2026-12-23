using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopDbSetup
{
    public static DbContextOptionsBuilder UseShopDb(this DbContextOptionsBuilder options, string connectionString) =>
        options.UseSqlite(connectionString).AddInterceptors(new SqliteUnicodeLower());
}
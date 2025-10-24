using Microsoft.EntityFrameworkCore;
using OrderAplication.Entities.Models;

namespace OrderAplication.Date.MSSQL
{
    public class StockMarketDbContext(DbContextOptions options) 
        : DbContext(options)
    {
 

        public DbSet<BuyOrder> BuyOrders { get; set; }
        public DbSet<SellOrder> SellOrders { get; set; }



    }
}

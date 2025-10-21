using GameShop_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameShop_Api.Data
{
    namespace GameShop_Api.Data
    {
        public class GameShopDbContext : DbContext
        {
            public GameShopDbContext(DbContextOptions<GameShopDbContext> options)
                : base(options)
            {
            }

            public DbSet<Booth> Booths { get; set; }
            public DbSet<Session> Sessions { get; set; }
        }
    }
}

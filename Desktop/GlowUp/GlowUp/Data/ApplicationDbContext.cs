using GlowUp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            builder.Entity<Order>().Property(o => o.Total).HasPrecision(18, 2);
            builder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
            builder.Entity<OrderItem>().HasOne(i => i.Order).WithMany(o => o.Items)
                .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);

            // NOVO: status isporuke, postojece porudzbine dobijaju "New"
            builder.Entity<Order>()
                .Property(o => o.FulfillmentStatus)
                .HasMaxLength(30)
                .HasDefaultValue("New");

            // Pocetni proizvodi - kategorije "Lice" i "Kosa"
            builder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Hidratantna krema za lice",
                    Category = "Lice",
                    Price = 1490,
                    Description = "Lagana dnevna krema sa hijaluronskom kiselinom, za sve tipove kože.",
                    StockQuantity = 40
                },
                new Product
                {
                    Id = 2,
                    Name = "Serum sa vitaminom C",
                    Category = "Lice",
                    Price = 2290,
                    Description = "Serum za ujednačen ten i blistav izgled kože.",
                    StockQuantity = 25
                },
                new Product
                {
                    Id = 3,
                    Name = "Gel za umivanje",
                    Category = "Lice",
                    Price = 990,
                    Description = "Nežan gel za svakodnevno čišćenje lica, bez parfema.",
                    StockQuantity = 60
                },
                new Product
                {
                    Id = 4,
                    Name = "Šampon za suvu kosu",
                    Category = "Kosa",
                    Price = 890,
                    Description = "Šampon sa arganovim uljem za hidrataciju i sjaj kose.",
                    StockQuantity = 50
                },
                new Product
                {
                    Id = 5,
                    Name = "Regenerator za kosu",
                    Category = "Kosa",
                    Price = 950,
                    Description = "Regenerator koji olakšava raščešljavanje i neguje vrhove.",
                    StockQuantity = 45
                },
                new Product
                {
                    Id = 6,
                    Name = "Maska za oštećenu kosu",
                    Category = "Kosa",
                    Price = 1690,
                    Description = "Intenzivna nega sa keratinom, jednom nedeljno.",
                    StockQuantity = 20
                }
            );
        }
    }
}

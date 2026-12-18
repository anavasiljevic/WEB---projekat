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
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Favorite> Favorites => Set<Favorite>();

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

            builder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Jedan korisnik = jedna recenzija po proizvodu
            builder.Entity<Review>()
                .HasIndex(r => new { r.ProductId, r.UserId })
                .IsUnique();

            builder.Entity<Favorite>()
                .HasOne(f => f.Product)
                .WithMany()
                .HasForeignKey(f => f.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Isti proizvod ne može dva puta u omiljene istog korisnika
            builder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.ProductId })
                .IsUnique();

            // Pocetni proizvodi - kategorije "Lice" i "Kosa"
            builder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Hidratantna krema za lice",
                Category = "Lice",
                Price = 4490,
                Description = "Lagana dnevna krema sa hijaluronskom kiselinom i aloe verom koja koži vraća vlagu i elastičnost. Brzo se upija, ne ostavlja mastan sloj i odlična je podloga za šminku. Pogodna je za sve tipove kože, uključujući osetljivu.",
                StockQuantity = 40,
                ImageUrl = "/images/products/krema-lice.jpg",
                HowToUse = "Nanesi ujutru i uveče na očišćeno lice i vrat.\nUtapkaj vrhovima prstiju kružnim pokretima dok se krema ne upije.\nPreko dana je kombinuj sa kremom sa SPF zaštitom."
            },
            new Product
            {
                Id = 2,
                Name = "Serum sa vitaminom C",
                Category = "Lice",
                Price = 2290,
                Description = "Koncentrisani serum sa 10% vitamina C koji posvetljuje ten, ublažava tamne fleke i daje koži zdrav sjaj. Antioksidansi štite kožu od uticaja zagađenja i sunca. Lagana tekstura se brzo upija.",
                StockQuantity = 25,
                ImageUrl = "/images/products/serum-vitamin-c.jpg",
                HowToUse = "Ujutru nanesi 3–4 kapi na očišćeno i tonirano lice.\nNežno utapkaj po celom licu, izbegavajući predeo oko očiju.\nSačekaj minut, pa nanesi hidratantnu kremu i SPF zaštitu."
            },
            new Product
            {
                Id = 3,
                Name = "Gel za umivanje",
                Category = "Lice",
                Price = 1990,
                Description = "Nežan gel bez parfema koji uklanja nečistoće, višak sebuma i ostatke šminke, a ne isušuje kožu. Sadrži pantenol koji umiruje kožu. Pogodan je za svakodnevnu upotrebu, i za osetljivu kožu.",
                StockQuantity = 60,
                ImageUrl = "/images/products/gel-za-umivanje.jpg",
                HowToUse = "Pokvasi lice mlakom vodom.\nUtrljaj malu količinu gela među dlanovima i masiraj lice 30–60 sekundi.\nIsperi vodom i lice nežno osuši peškirom.\nKoristi ujutru i uveče."
            },
            new Product
            {
                Id = 4,
                Name = "Šampon za suvu kosu",
                Category = "Kosa",
                Price = 2090,
                Description = "Hranljivi šampon sa arganovim uljem i proteinima svile koji nežno čisti i vraća vlagu suvoj i krutoj kosi. Kosa posle pranja postaje mekša, sjajnija i lakša za raščešljavanje. Ne sadrži sulfate.",
                StockQuantity = 50,
                ImageUrl = "/images/products/sampon-suva-kosa.jpg",
                HowToUse = "Nanesi na dobro pokvašenu kosu.\nUmasiraj u kožu glave dok se ne napravi pena.\nIsperi mlakom vodom, a po potrebi ponovi.\nZa najbolji rezultat posle koristi Regenerator za kosu."
            },
            new Product
            {
                Id = 5,
                Name = "Regenerator za kosu",
                Category = "Kosa",
                Price = 1250,
                Description = "Regenerator sa šea puterom koji zatvara krljušti vlasi, olakšava raščešljavanje i neguje oštećene vrhove. Ne otežava kosu, a daje joj mekoću i prijatan miris.",
                StockQuantity = 45,
                ImageUrl = "/images/products/regenerator-kosa.jpg",
                HowToUse = "Posle pranja šamponom blago iscedi višak vode iz kose.\nNanesi regenerator na dužine i vrhove, ne na koren.\nOstavi da deluje 2–3 minuta.\nTemeljno isperi mlakom vodom."
            },
            new Product
            {
                Id = 6,
                Name = "Maska za oštećenu kosu",
                Category = "Kosa",
                Price = 1690,
                Description = "Intenzivna maska sa keratinom i kokosovim uljem za kosu oštećenu farbanjem, peglom i fenom. Obnavlja strukturu vlasi, smanjuje lomljenje i vraća prirodan sjaj već posle prve upotrebe.",
                StockQuantity = 20,
                ImageUrl = "/images/products/maska-kosa.jpg",
                HowToUse = "Posle pranja šamponom nanesi masku na vlažnu kosu, od sredine dužine do vrhova.\nRaščešljaj kosu češljem sa retkim zupcima.\nOstavi da deluje 10–15 minuta.\nIsperi i koristi jednom do dva puta nedeljno."
            },
            new Product
            {
                Id = 7,
                Name = "Tonik sa ružinom vodicom",
                Category = "Lice",
                Price = 1190,
                Description = "Osvežavajući tonik bez alkohola sa prirodnom ružinom vodicom koji umiruje kožu, sužava pore i vraća koži prirodnu pH ravnotežu. Priprema kožu da bolje upije serum i kremu.",
                StockQuantity = 35,
                ImageUrl = "/images/products/tonik-ruza.jpg",
                HowToUse = "Posle umivanja natopi vaticu tonikom.\nNežno prevuci preko lica i vrata, bez trljanja.\nMožeš ga i utapkati dlanovima.\nNastavi sa serumom ili kremom."
            },
            new Product
            {
                Id = 8,
                Name = "Krema za predeo oko očiju",
                Category = "Lice",
                Price = 1890,
                Description = "Lagana krema sa kofeinom i peptidima, namenjena osetljivoj koži oko očiju. Smanjuje otekline i podočnjake, hidrira i ublažava sitne bore. Oftalmološki testirana.",
                StockQuantity = 30,
                ImageUrl = "/images/products/krema-oci.jpg",
                HowToUse = "Uzmi količinu veličine zrna graška za oba oka.\nDomalim prstom utapkaj kremu ispod oka, od unutrašnjeg ka spoljnom uglu.\nNe nanosi na kapke i ne trljaj.\nKoristi ujutru i uveče."
            },
            new Product
            {
                Id = 9,
                Name = "Arganovo ulje za kosu",
                Category = "Kosa",
                Price = 1390,
                Description = "Čisto, hladno ceđeno arganovo ulje koje neguje suve vrhove, smanjuje kovrdžanje i daje kosi svilenkast sjaj. Može se koristiti na vlažnoj i suvoj kosi, kao i kao noćna nega.",
                StockQuantity = 40,
                ImageUrl = "/images/products/ulje-kosa.jpg",
                HowToUse = "Utrljaj 2–3 kapi ulja među dlanovima.\nRasporedi po dužinama i vrhovima vlažne ili suve kose.\nNe nanosi na koren da kosa ne bi izgledala masno.\nZa dubinsku negu ostavi preko noći i ujutru operi kosu."
            },
            new Product
            {
                Id = 10,
                Name = "Sprej za zaštitu od toplote",
                Category = "Kosa",
                Price = 1490,
                Description = "Lagani sprej koji štiti kosu od toplote fena, pegle i figaro uvijača do 230°C. Sprečava isušivanje i lomljenje, ne otežava kosu i ne ostavlja lepljiv trag.",
                StockQuantity = 45,
                ImageUrl = "/images/products/sprej-toplota.jpg",
                HowToUse = "Pre feniranja ili peglanja dobro protresi bočicu.\nNaprskaj ravnomerno po vlažnoj ili suvoj kosi sa udaljenosti od 20 cm.\nRaščešljaj da se sprej rasporedi po celoj dužini.\nNastavi sa oblikovanjem kose."
            },
            new Product
            {
                Id = 11,
                Name = "Maska za lice sa roze glinom",
                Category = "Lice",
                Price = 1290,
                Description = "Nežna maska sa roze kaolin glinom koja dubinski čisti pore, upija višak sebuma i osvežava umoran ten. Pogodna je za mešovitu i osetljivu kožu, jer čisti bez isušivanja. Koža posle upotrebe je mekana i ujednačena.",
                StockQuantity = 30,
                ImageUrl = "/images/products/maska-lice.jpg",
                HowToUse = "Nanesi ravnomeran sloj na očišćeno, suvo lice, izbegavajući oči i usne.\nOstavi da deluje 10 minuta, dok se maska ne osuši.\nSkini je mlakom vodom kružnim pokretima.\nKoristi jednom do dva puta nedeljno."
            },
            new Product
            {
                Id = 12,
                Name = "Glina za masnu kosu",
                Category = "Kosa",
                Price = 1990,
                Description = "Tretman sa zelenom glinom za kožu glave koji upija višak sebuma i produžava osećaj sveže, čiste kose. Daje volumen kod korena i umiruje nadraženo teme. Namenjen je kosi koja se brzo masti.",
                StockQuantity = 25,
                ImageUrl = "/images/products/glina-masna-kosa.jpg",
                HowToUse = "Pre pranja nanesi glinu na vlažnu kožu glave, po razdeljcima.\nNežno umasiraj vrhovima prstiju.\nOstavi da deluje 5–10 minuta.\nIsperi, pa operi kosu šamponom.\nKoristi jednom nedeljno."
            }

            );

        }
    }
}

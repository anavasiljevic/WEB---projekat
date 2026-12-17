using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlowUp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHowToUse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HowToUse",
                table: "Products",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Lagana dnevna krema sa hijaluronskom kiselinom i aloe verom koja koži vraća vlagu i elastičnost. Brzo se upija, ne ostavlja mastan sloj i odlična je podloga za šminku. Pogodna je za sve tipove kože, uključujući osetljivu.", "Nanesi ujutru i uveče na očišćeno lice i vrat.\nUtapkaj vrhovima prstiju kružnim pokretima dok se krema ne upije.\nPreko dana je kombinuj sa kremom sa SPF zaštitom." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Koncentrisani serum sa 10% vitamina C koji posvetljuje ten, ublažava tamne fleke i daje koži zdrav sjaj. Antioksidansi štite kožu od uticaja zagađenja i sunca. Lagana tekstura se brzo upija.", "Ujutru nanesi 3–4 kapi na očišćeno i tonirano lice.\nNežno utapkaj po celom licu, izbegavajući predeo oko očiju.\nSačekaj minut, pa nanesi hidratantnu kremu i SPF zaštitu." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Nežan gel bez parfema koji uklanja nečistoće, višak sebuma i ostatke šminke, a ne isušuje kožu. Sadrži pantenol koji umiruje kožu. Pogodan je za svakodnevnu upotrebu, i za osetljivu kožu.", "Pokvasi lice mlakom vodom.\nUtrljaj malu količinu gela među dlanovima i masiraj lice 30–60 sekundi.\nIsperi vodom i lice nežno osuši peškirom.\nKoristi ujutru i uveče." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Hranljivi šampon sa arganovim uljem i proteinima svile koji nežno čisti i vraća vlagu suvoj i krutoj kosi. Kosa posle pranja postaje mekša, sjajnija i lakša za raščešljavanje. Ne sadrži sulfate.", "Nanesi na dobro pokvašenu kosu.\nUmasiraj u kožu glave dok se ne napravi pena.\nIsperi mlakom vodom, a po potrebi ponovi.\nZa najbolji rezultat posle koristi Regenerator za kosu." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Regenerator sa šea puterom koji zatvara krljušti vlasi, olakšava raščešljavanje i neguje oštećene vrhove. Ne otežava kosu, a daje joj mekoću i prijatan miris.", "Posle pranja šamponom blago iscedi višak vode iz kose.\nNanesi regenerator na dužine i vrhove, ne na koren.\nOstavi da deluje 2–3 minuta.\nTemeljno isperi mlakom vodom." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Intenzivna maska sa keratinom i kokosovim uljem za kosu oštećenu farbanjem, peglom i fenom. Obnavlja strukturu vlasi, smanjuje lomljenje i vraća prirodan sjaj već posle prve upotrebe.", "Posle pranja šamponom nanesi masku na vlažnu kosu, od sredine dužine do vrhova.\nRaščešljaj kosu češljem sa retkim zupcima.\nOstavi da deluje 10–15 minuta.\nIsperi i koristi jednom do dva puta nedeljno." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Osvežavajući tonik bez alkohola sa prirodnom ružinom vodicom koji umiruje kožu, sužava pore i vraća koži prirodnu pH ravnotežu. Priprema kožu da bolje upije serum i kremu.", "Posle umivanja natopi vaticu tonikom.\nNežno prevuci preko lica i vrata, bez trljanja.\nMožeš ga i utapkati dlanovima.\nNastavi sa serumom ili kremom." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Lagana krema sa kofeinom i peptidima, namenjena osetljivoj koži oko očiju. Smanjuje otekline i podočnjake, hidrira i ublažava sitne bore. Oftalmološki testirana.", "Uzmi količinu veličine zrna graška za oba oka.\nDomalim prstom utapkaj kremu ispod oka, od unutrašnjeg ka spoljnom uglu.\nNe nanosi na kapke i ne trljaj.\nKoristi ujutru i uveče." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Čisto, hladno ceđeno arganovo ulje koje neguje suve vrhove, smanjuje kovrdžanje i daje kosi svilenkast sjaj. Može se koristiti na vlažnoj i suvoj kosi, kao i kao noćna nega.", "Utrljaj 2–3 kapi ulja među dlanovima.\nRasporedi po dužinama i vrhovima vlažne ili suve kose.\nNe nanosi na koren da kosa ne bi izgledala masno.\nZa dubinsku negu ostavi preko noći i ujutru operi kosu." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Lagani sprej koji štiti kosu od toplote fena, pegle i figaro uvijača do 230°C. Sprečava isušivanje i lomljenje, ne otežava kosu i ne ostavlja lepljiv trag.", "Pre feniranja ili peglanja dobro protresi bočicu.\nNaprskaj ravnomerno po vlažnoj ili suvoj kosi sa udaljenosti od 20 cm.\nRaščešljaj da se sprej rasporedi po celoj dužini.\nNastavi sa oblikovanjem kose." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Nežna maska sa roze kaolin glinom koja dubinski čisti pore, upija višak sebuma i osvežava umoran ten. Pogodna je za mešovitu i osetljivu kožu, jer čisti bez isušivanja. Koža posle upotrebe je mekana i ujednačena.", "Nanesi ravnomeran sloj na očišćeno, suvo lice, izbegavajući oči i usne.\nOstavi da deluje 10 minuta, dok se maska ne osuši.\nSkini je mlakom vodom kružnim pokretima.\nKoristi jednom do dva puta nedeljno." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "HowToUse" },
                values: new object[] { "Tretman sa zelenom glinom za kožu glave koji upija višak sebuma i produžava osećaj sveže, čiste kose. Daje volumen kod korena i umiruje nadraženo teme. Namenjen je kosi koja se brzo masti.", "Pre pranja nanesi glinu na vlažnu kožu glave, po razdeljcima.\nNežno umasiraj vrhovima prstiju.\nOstavi da deluje 5–10 minuta.\nIsperi, pa operi kosu šamponom.\nKoristi jednom nedeljno." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HowToUse",
                table: "Products");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Lagana dnevna krema sa hijaluronskom kiselinom, za sve tipove kože.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Serum za ujednačen ten i blistav izgled kože.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Nežan gel za svakodnevno čišćenje lica, bez parfema.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Šampon sa arganovim uljem za hidrataciju i sjaj kose.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Regenerator koji olakšava raščešljavanje i neguje vrhove.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Intenzivna nega sa keratinom, jednom nedeljno.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "Osvežavajući tonik koji umiruje kožu i vraća joj prirodnu ravnotežu.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "Lagana krema sa kofeinom koja smanjuje podočnjake i otekline.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                column: "Description",
                value: "Čisto arganovo ulje za sjaj, mekoću i zaštitu suvih vrhova.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: "Štiti kosu od fena i pegle do 230°C, bez otežavanja.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                column: "Description",
                value: "Nežna maska sa roze glinom koja čisti pore i ostavlja kožu mekom i blistavom.");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                column: "Description",
                value: "Zelena glina sa mentom koja upija višak masnoće sa temena i daje kosi svežinu i volumen.");
        }
    }
}

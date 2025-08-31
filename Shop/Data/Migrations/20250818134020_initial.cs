using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shop.Data.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<float>(type: "real", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImagePath", "Manufacturer", "Name", "Price", "Type" },
                values: new object[,]
                {
                    { 1, "Классическая хлопковая футболка", "/images/products/tshirt_basic.jpg", "UniWear", "Футболка Basic", 999f, "Футболка" },
                    { 2, "Синие джинсы облегающего кроя", "/images/products/jeans_slim.jpg", "DenimPro", "Джинсы Slim", 3499f, "Джинсы" },
                    { 3, "Стильная куртка-бомбер на молнии", "/images/products/jacket_bomber.jpg", "UrbanStyle", "Куртка-бомбер", 5999f, "Куртка" },
                    { 4, "Белые кеды из искусственной кожи", "/images/products/sneakers_classic.jpg", "StepUp", "Кеды Classic", 2799f, "Обувь" },
                    { 5, "Худи свободного кроя с капюшоном", "/images/products/hoodie_oversize.jpg", "StreetMood", "Худи Oversize", 2499f, "Толстовка" },
                    { 6, "Летнее платье прямого силуэта", "/images/products/dress_casual.jpg", "FashionLine", "Платье Casual", 3199f, "Платье" },
                    { 7, "Классический пиджак для офиса", "/images/products/blazer_classic.jpg", "FormalWear", "Пиджак Classic", 6999f, "Пиджак" },
                    { 8, "Джинсовые шорты светло-синего цвета", "/images/products/shorts_denim.jpg", "DenimPro", "Шорты Denim", 1999f, "Шорты" },
                    { 9, "Хлопковая рубашка в красную клетку", "/images/products/shirt_plaid.jpg", "CasualTrend", "Рубашка в клетку", 2299f, "Рубашка" },
                    { 10, "Тёплая парка с капюшоном", "/images/products/parka.jpg", "NordWear", "Куртка-парка", 8999f, "Куртка" },
                    { 11, "Лёгкая юбка миди с цветочным принтом", "/images/products/skirt_midi.jpg", "FashionLine", "Юбка Midi", 2599f, "Юбка" },
                    { 12, "Хлопковое поло с воротником", "/images/products/polo_sport.jpg", "UniWear", "Поло Sport", 1799f, "Футболка" },
                    { 13, "Тёплый шерстяной свитер", "/images/products/sweater_wool.jpg", "WinterStyle", "Свитер Wool", 3999f, "Свитер" },
                    { 14, "Лёгкий пуховик на осень", "/images/products/down_jacket.jpg", "NordWear", "Пуховик Light", 10999f, "Куртка" },
                    { 15, "Кожаные сандалии для лета", "/images/products/sandals.jpg", "StepUp", "Сандалии Summer", 2399f, "Обувь" },
                    { 16, "Городской рюкзак на каждый день", "/images/products/backpack_city.jpg", "UrbanStyle", "Рюкзак City", 3499f, "Аксессуар" },
                    { 17, "Кардиган крупной вязки", "/images/products/cardigan_knit.jpg", "WinterStyle", "Кардиган Knit", 4599f, "Свитер" },
                    { 18, "Классическая бейсболка", "/images/products/cap_classic.jpg", "StreetMood", "Кепка Classic", 999f, "Аксессуар" },
                    { 19, "Лёгкие беговые кроссовки", "/images/products/sneakers_runner.jpg", "StepUp", "Кроссовки Runner", 4999f, "Обувь" },
                    { 20, "Элегантное вечернее платье", "/images/products/dress_evening.jpg", "FashionLine", "Платье Evening", 12999f, "Платье" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "AspNetUsers");
        }
    }
}

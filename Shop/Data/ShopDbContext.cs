using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shop.Models;

namespace Shop.Data
{
    public class ShopDbContext : IdentityDbContext<User>
    {
        public DbSet<Product> Products { get; set; }
        public ShopDbContext(DbContextOptions<ShopDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Футболка Basic",
                    Type = "Футболки",
                    Description = "Классическая хлопковая футболка",
                    Price = 999,
                    ImagePath = "/images/products/tshirt_basic.jpg",
                    Manufacturer = "UniWear"
                },
                new Product
                {
                    Id = 2,
                    Name = "Джинсы Slim",
                    Type = "Джинсы",
                    Description = "Синие джинсы облегающего кроя",
                    Price = 3499,
                    ImagePath = "/images/products/jeans_slim.jpg",
                    Manufacturer = "DenimPro"
                },
                new Product
                {
                    Id = 3,
                    Name = "Куртка-бомбер",
                    Type = "Куртки",
                    Description = "Стильная куртка-бомбер на молнии",
                    Price = 5999,
                    ImagePath = "/images/products/jacket_bomber.jpg",
                    Manufacturer = "UrbanStyle"
                },
                new Product
                {
                    Id = 4,
                    Name = "Кеды Classic",
                    Type = "Обувь",
                    Description = "Белые кеды из искусственной кожи",
                    Price = 2799,
                    ImagePath = "/images/products/sneakers_classic.jpg",
                    Manufacturer = "StepUp"
                },
                new Product
                {
                    Id = 5,
                    Name = "Худи Oversize",
                    Type = "Толстовки",
                    Description = "Худи свободного кроя с капюшоном",
                    Price = 2499,
                    ImagePath = "/images/products/hoodie_oversize.jpg",
                    Manufacturer = "StreetMood"
                },
                new Product
                {
                    Id = 6,
                    Name = "Платье Casual",
                    Type = "Платья",
                    Description = "Летнее платье прямого силуэта",
                    Price = 3199,
                    ImagePath = "/images/products/dress_casual.jpg",
                    Manufacturer = "FashionLine"
                },
                new Product
                {
                    Id = 7,
                    Name = "Пиджак Classic",
                    Type = "Пиджаки",
                    Description = "Классический пиджак для офиса",
                    Price = 6999,
                    ImagePath = "/images/products/blazer_classic.jpg",
                    Manufacturer = "FormalWear"
                },
                new Product
                {
                    Id = 8,
                    Name = "Шорты Denim",
                    Type = "Шорты",
                    Description = "Джинсовые шорты светло-синего цвета",
                    Price = 1999,
                    ImagePath = "/images/products/shorts_denim.jpg",
                    Manufacturer = "DenimPro"
                },
                new Product
                {
                    Id = 9,
                    Name = "Рубашка в клетку",
                    Type = "Рубашки",
                    Description = "Хлопковая рубашка в красную клетку",
                    Price = 2299,
                    ImagePath = "/images/products/shirt_plaid.jpg",
                    Manufacturer = "CasualTrend"
                },
                new Product
                {
                    Id = 10,
                    Name = "Куртка-парка",
                    Type = "Куртки",
                    Description = "Тёплая парка с капюшоном",
                    Price = 8999,
                    ImagePath = "/images/products/parka.jpg",
                    Manufacturer = "NordWear"
                },
                new Product
                {
                    Id = 11,
                    Name = "Юбка Midi",
                    Type = "Юбки",
                    Description = "Лёгкая юбка миди с цветочным принтом",
                    Price = 2599,
                    ImagePath = "/images/products/skirt_midi.jpg",
                    Manufacturer = "FashionLine"
                },
                new Product
                {
                    Id = 12,
                    Name = "Поло Sport",
                    Type = "Футболки",
                    Description = "Хлопковое поло с воротником",
                    Price = 1799,
                    ImagePath = "/images/products/polo_sport.jpg",
                    Manufacturer = "UniWear"
                },
                new Product
                {
                    Id = 13,
                    Name = "Свитер Wool",
                    Type = "Свитера",
                    Description = "Тёплый шерстяной свитер",
                    Price = 3999,
                    ImagePath = "/images/products/sweater_wool.jpg",
                    Manufacturer = "WinterStyle"
                },
                new Product
                {
                    Id = 14,
                    Name = "Пуховик Light",
                    Type = "Куртки",
                    Description = "Лёгкий пуховик на осень",
                    Price = 10999,
                    ImagePath = "/images/products/down_jacket.jpg",
                    Manufacturer = "NordWear"
                },
                new Product
                {
                    Id = 15,
                    Name = "Сандалии Summer",
                    Type = "Обувь",
                    Description = "Кожаные сандалии для лета",
                    Price = 2399,
                    ImagePath = "/images/products/sandals.jpg",
                    Manufacturer = "StepUp"
                },
                new Product
                {
                    Id = 16,
                    Name = "Рюкзак City",
                    Type = "Аксессуары",
                    Description = "Городской рюкзак на каждый день",
                    Price = 3499,
                    ImagePath = "/images/products/backpack_city.jpg",
                    Manufacturer = "UrbanStyle"
                },
                new Product
                {
                    Id = 17,
                    Name = "Кардиган Knit",
                    Type = "Свитера",
                    Description = "Кардиган крупной вязки",
                    Price = 4599,
                    ImagePath = "/images/products/cardigan_knit.jpg",
                    Manufacturer = "WinterStyle"
                },
                new Product
                {
                    Id = 18,
                    Name = "Кепка Classic",
                    Type = "Аксессуары",
                    Description = "Классическая бейсболка",
                    Price = 999,
                    ImagePath = "/images/products/cap_classic.jpg",
                    Manufacturer = "StreetMood"
                },
                new Product
                {
                    Id = 19,
                    Name = "Кроссовки Runner",
                    Type = "Обувь",
                    Description = "Лёгкие беговые кроссовки",
                    Price = 4999,
                    ImagePath = "/images/products/sneakers_runner.jpg",
                    Manufacturer = "StepUp"
                },
                new Product
                {
                    Id = 20,
                    Name = "Платье Evening",
                    Type = "Платья",
                    Description = "Элегантное вечернее платье",
                    Price = 12999,
                    ImagePath = "/images/products/dress_evening.jpg",
                    Manufacturer = "FashionLine"
                }
            );
        }

    }
}

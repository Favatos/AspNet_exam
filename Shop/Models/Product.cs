namespace Shop.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    public string? ImagePath { get; set; }
    public string Manufacturer { get; set; } = null!;
}

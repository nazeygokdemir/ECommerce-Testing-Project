namespace Core;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } // BUG: Negatif fiyata izin veriyor, set bloğunda kontrol yok.
    public int Stock { get; set; }
}
namespace Core;

public class Cart
{
    public List<Product> Products { get; private set; } = new();
    public decimal TotalPrice { get; private set; }

    public void AddProduct(Product product)
    {
        Products.Add(product);
        TotalPrice += product.Price;
    }

    public void RemoveProduct(Product product)
    {
        Products.Remove(product);
        // BUG: Ürün sepetten siliniyor ama TotalPrice'dan fiyatı düşülmüyor!
    }

    public void Clear()
    {
        Products.Clear();
        TotalPrice = 0;
    }
}
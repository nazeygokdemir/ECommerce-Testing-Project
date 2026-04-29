using Core;
using NUnit.Framework;

namespace Tests;

[TestFixture]
public class ECommerceTests
{
    private Cart _cart;
    private OrderService _orderService;

    [SetUp]
    public void Setup()
    {
        _cart = new Cart();
        _orderService = new OrderService();
    }

    // ==========================================
    // 1. UNIT TESTS (WHITE BOX) - İç mantığı test eder
    // ==========================================

    [Test]
    public void Unit_AddProduct_ShouldIncreaseTotalPrice()
    {
        // Arrange
        var p = new Product { Id = 1, Name = "Laptop", Price = 1000m };
        
        // Act
        _cart.AddProduct(p);
        
        // Assert
        Assert.That(_cart.TotalPrice, Is.EqualTo(1000m)); // PASS
    }

    [Test]
    public void Unit_RemoveProduct_ShouldDecreaseTotalPrice()
    {
        // Arrange
        var p = new Product { Id = 1, Name = "Laptop", Price = 1000m };
        _cart.AddProduct(p);
        
        // Act
        _cart.RemoveProduct(p);
        
        // Assert
        Assert.That(_cart.TotalPrice, Is.EqualTo(0m)); // FAIL (Kasıtlı Bug: Fiyat düşmüyor)
    }

    [Test]
    public void Unit_ProductPrice_ShouldNotBeNegative()
    {
        // Arrange & Act
        var p = new Product { Id = 2, Name = "Mouse", Price = -50m };
        
        // Assert
        Assert.That(p.Price, Is.GreaterThanOrEqualTo(0)); // FAIL (Kasıtlı Bug: Negatif fiyata izin var)
    }

    // ==========================================
    // 2. BLACK BOX TESTS - Sadece girdi/çıktıya bakar
    // ==========================================

    [Test]
    public void BlackBox_PlaceOrder_WithValidCart_ReturnsTrue()
    {
        // Arrange
        _cart.AddProduct(new Product { Id = 1, Price = 100m });

        // Act
        bool result = _orderService.PlaceOrder(_cart);

        // Assert
        Assert.That(result, Is.True); // PASS
    }

    [Test]
    public void BlackBox_PlaceOrder_WithEmptyCart_ShouldReturnFalse()
    {
        // Act
        bool result = _orderService.PlaceOrder(_cart);

        // Assert
        Assert.That(result, Is.False, "Boş sepetle sipariş verilememeli."); // FAIL (Kasıtlı Bug: Boş sipariş geçiyor)
    }

    // ==========================================
    // 3. GRAY BOX TESTS - Hem çıktıya hem de iç veri durumuna (data state) bakar
    // ==========================================

    [Test]
    public void GrayBox_AddProduct_ShouldUpdateInternalListCount()
    {
        // Act
        _cart.AddProduct(new Product { Id = 1 });

        // Assert
        Assert.That(_cart.Products.Count, Is.EqualTo(1)); // PASS
    }

    [Test]
    public void GrayBox_SuccessfulOrder_ShouldClearCartInternalState()
    {
        // Arrange
        _cart.AddProduct(new Product { Id = 1, Price = 100m });

        // Act
        _orderService.PlaceOrder(_cart);

        // Assert
        Assert.That(_cart.Products.Count, Is.EqualTo(0), "Sipariştensonra sepet temizlenmeli."); // FAIL (Kasıtlı Bug: Sepet temizlenmiyor)
    }

    // ==========================================
    // 4. INTEGRATION TESTS - Modüller arası etkileşim
    // ==========================================

    [Test]
    public void Integration_OrderProcess_CalculatesCorrectTotalBeforePayment()
    {
        // Arrange
        var p1 = new Product { Id = 1, Price = 200m };
        var p2 = new Product { Id = 2, Price = 300m };
        _cart.AddProduct(p1);
        _cart.AddProduct(p2);

        // Act
        var orderResult = _orderService.PlaceOrder(_cart);

        // Assert
        Assert.That(_cart.TotalPrice, Is.EqualTo(500m)); // PASS
        Assert.That(orderResult, Is.True); // PASS
    }

    [Test]
    public void Integration_OrderProcess_WithInsufficientStock_ShouldFail()
    {
        // Arrange
        var p = new Product { Id = 1, Price = 500m, Stock = 0 }; // Stok Yok!
        _cart.AddProduct(p);

        // Act
        var result = _orderService.PlaceOrder(_cart);

        // Assert
        Assert.That(result, Is.False, "Stok yetersizken sipariş tamamlanamamalı."); // FAIL (Kasıtlı Bug: Stoksuz ürün satılıyor)
    }

    [Test]
    public void Integration_CartClear_ReflectsOnOrderService()
    {
        // Arrange
        _cart.AddProduct(new Product { Id = 1, Price = 100m });
        _cart.Clear(); // Kullanıcı sepeti temizledi

        // Act
        var result = _orderService.PlaceOrder(_cart);

        // Assert
        Assert.That(result, Is.False, "Temizlenmiş bir sepet OrderService'den geçmemeli."); // FAIL (Kasıtlı Bug: Toplam fiyat sıfır olsa da sipariş geçiyor)
    }
}
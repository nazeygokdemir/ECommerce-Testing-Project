namespace Core;

public class OrderService
{
    public bool PlaceOrder(Cart cart)
    {
        // BUG: Sepet boş mu diye kontrol edilmiyor (Boş sepetle sipariş geçilebiliyor).
        // BUG: Ürünlerin stok miktarı (Stock) kontrol edilmiyor.
        // BUG: Başarılı sipariş sonrası cart.Clear() çağrılıp sepet temizlenmiyor.

        if (cart.TotalPrice >= 0) // Hatalı mantık, 0 olsa bile onay veriyor
        {
            return true; // Ödeme başarılı kabul ediliyor
        }
        
        return false;
    }
}
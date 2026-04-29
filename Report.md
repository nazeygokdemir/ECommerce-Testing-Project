# E-Ticaret Sistemi Test ve Hata (Bug) Raporu

Bu rapor, geliştirilen E-Commerce uygulaması üzerinde koşulan NUnit testlerinin sonuçlarını ve sistemdeki bilerek bırakılan mimari hataları belgelemektedir.

## 1. Test Çalıştırma Ortamı ve Sonuç Özeti
* **IDE:** Visual Studio Code
* **Test Framework:** NUnit
* **Toplam Test Sayısı:** 10
* **Başarılı (PASS) Test:** 4
* **Başarısız (FAIL) Test:** 6

---

## 2. Başarılı (PASS) Olan Testler
Bu testler, sistemin doğru çalışan kısımlarını doğrulamıştır:
1. `Unit_AddProduct_ShouldIncreaseTotalPrice`: Sepete ürün eklendiğinde fiyat doğru hesaplanıyor.
2. `BlackBox_PlaceOrder_WithValidCart_ReturnsTrue`: Dolu bir sepetle sipariş başarıyla veriliyor.
3. `GrayBox_AddProduct_ShouldUpdateInternalListCount`: Sepete ürün eklendiğinde arka plandaki liste eleman sayısı doğru artıyor.
4. `Integration_OrderProcess_CalculatesCorrectTotalBeforePayment`: Çoklu ürün eklendiğinde toplam sepet tutarı sipariş servisine doğru aktarılıyor.

---

## 3. Başarısız (FAIL) Olan Testler ve Yakalanan BUG'lar

Aşağıdaki testler, sistemde bilerek bırakılan mantık hatalarını (bug) yakalamış ve bu yüzden **FAIL** vermiştir:

| Test Adı | Kategori | Neden Kaldı? (Hata Kök Nedeni) |
| :--- | :--- | :--- |
| `Unit_RemoveProduct_ShouldDecreaseTotalPrice` | White Box | **Cart.cs Bug:** `RemoveProduct` metodunda ürün listeden siliniyor ancak ürünün fiyatı `TotalPrice` değerinden düşülmüyor. Sepet tutarı yanlış kalıyor. |
| `Unit_ProductPrice_ShouldNotBeNegative` | White Box | **Product.cs Bug:** Ürün fiyatı set edilirken sıfırdan küçük olamayacağına dair bir kontrol yok. Sistem eksi (-) fiyata izin veriyor. |
| `BlackBox_PlaceOrder_WithEmptyCart_ShouldReturnFalse` | Black Box | **OrderService.cs Bug:** `PlaceOrder` metodu, sepetin içinde ürün olup olmadığını kontrol etmiyor. Müşteri boş sepetle sipariş geçebiliyor. |
| `GrayBox_SuccessfulOrder_ShouldClearCartInternalState` | Gray Box | **OrderService.cs Bug:** Sipariş başarıyla tamamlandıktan sonra sepetin hafızadan temizlenmesi (`cart.Clear()`) işlemi unutulmuş. |
| `Integration_OrderProcess_WithInsufficientStock_ShouldFail`| Integration | **OrderService.cs Bug:** Sipariş işlemi sırasında eklenen ürünlerin stok (`Stock`) miktarı kontrol edilmiyor. Stokta olmayan (0 adet) ürünler satılabiliyor. |
| `Integration_CartClear_ReflectsOnOrderService` | Integration | **OrderService.cs Bug:** Kullanıcı sepeti temizlese bile, `PlaceOrder` metodu sepet tutarı kontrolünü `TotalPrice >= 0` gibi hatalı bir mantıkla yaptığı için (0 olsa bile) siparişe onay veriyor. |

---

## 4. Sonuç ve Çözüm Önerileri
Sistemin güvenli bir şekilde çalışabilmesi için `OrderService.cs` içerisine stok ve boş sepet kontrolleri (Guard Clauses) eklenmeli, `Cart.cs` içerisindeki ürün silme mantığı fiyatı güncelleyecek şekilde düzeltilmelidir.
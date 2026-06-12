using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.IntegrationTests;

/// <summary>
/// Integration Test: OrderIntegrationTests
/// Cart + OrderService + DiscountService bileşenlerinin birlikte doğru çalışmasını test eder.
/// Teknikler: EP, BVA, Senaryo tabanlı entegrasyon
/// Test #: IT-01..IT-04  |  4 Test  |  2 PASS + 2 FAIL
/// </summary>
[TestFixture]
public class OrderIntegrationTests
{
    // IT-01 ─────────────────────────────────────────────────
    // EP: Geçerli – Stok var, sepet dolu, minimum tutar yok
    // BEKLENED: PASS
    [Test]
    public void IT01_CreateOrder_ValidCart_ReducesStockAndClearsCart()
    {
        var cart = new Cart();
        var p1 = new Product(1, "P1", 100m, 10);
        cart.AddProduct(p1, 2);
        var orderService = new OrderService();

        bool result = orderService.CreateOrder(cart);

        Assert.That(result, Is.True);
        Assert.That(p1.Stock, Is.EqualTo(8));
        Assert.That(cart.GetProducts().Count, Is.EqualTo(0));
    }

    // IT-02 ─────────────────────────────────────────────────
    // BVA: Boş sepet (0 ürün) → Sipariş başarısız
    // BEKLENED: PASS
    [Test]
    public void IT02_CreateOrder_EmptyCart_ReturnsFalse()
    {
        var cart = new Cart();
        var orderService = new OrderService();

        bool result = orderService.CreateOrder(cart);

        Assert.That(result, Is.False);
    }

    // IT-03 ─────────────────────────────────────────────────
    // HasMinimumOrderAmount doğrudan test – Total > Min → TRUE dönmeli
    // BVA: total=200, minAmount=100 (sınır üstü)
    // KASITLI BUG (Minimum Sipariş Bug'ı): (200 < 100) = false → Metot FALSE döndürüyor
    // BEKLENED: FAIL ← Bug yakalıyor
    [Test]
    public void IT03_HasMinimumOrderAmount_TotalAboveMinimum_ShouldReturnTrue_BUG()
    {
        var orderService = new OrderService(minimumOrderAmount: 100m);

        bool result = orderService.HasMinimumOrderAmount(200m);

        // Doğru beklenti: total(200) >= min(100) → TRUE
        // Bug sonucu: (200 < 100) = FALSE
        Assert.That(result, Is.True);
    }

    // IT-04 ─────────────────────────────────────────────────
    // Entegrasyon: Stok tam 0 olan ürün sepete eklenmemeli
    // BVA: Stock = 0 (tam sınır değer)
    // KASITLI BUG (Stok Bug'ı): `Stock < 0` kontrolü → Stock==0'da geçiyor
    // BEKLENED: FAIL ← Bug yakalıyor
    [Test]
    public void IT04_AddProductWithZeroStock_ShouldNotAllowAddToCart_BUG()
    {
        var cart = new Cart();
        var p1 = new Product(1, "OutOfStock", 50m, 0);

        // Doğru davranış: Stok 0 iken sepete eklenememeli
        // Bug davranışı: Stock < 0 kontrolü; Stock==0 geçiyor, exception fırlatılmıyor
        Assert.Throws<InvalidOperationException>(() => cart.AddProduct(p1, 1));
    }
}

using NUnit.Framework;
using ECommerceApp.Core;
using System;

namespace ECommerceApp.Tests.UnitTests;

/// <summary>
/// Gray-Box Test: GrayBoxTests
/// Kısmi iç bilgiyle; hem dış davranış hem iç durum doğrulanır.
/// Teknikler: State-based testing, EP, BVA
/// Test #: GB-01..GB-04  |  4 Test  |  2 PASS + 2 FAIL
/// </summary>
[TestFixture]
public class GrayBoxTests
{
    // GB-01 ─────────────────────────────────────────────────
    // Gray-Box: Hem miktar hem toplam fiyat tutarlılığı
    // BEKLENED: PASS
    [Test]
    public void GB01_AddProduct_QuantityAndTotalPrice_AreConsistent()
    {
        var cart = new Cart();
        var p1 = new Product(1, "P1", 50m, 10);

        cart.AddProduct(p1, 3);

        var products = cart.GetProducts();
        Assert.That(products.ContainsKey(p1), Is.True);
        Assert.That(products[p1], Is.EqualTo(3));
        Assert.That(cart.GetTotalPrice(), Is.EqualTo(150m));
    }

    // GB-02 ─────────────────────────────────────────────────
    // Gray-Box: Aynı ürünün çok kez eklenmesi iç sayaç kontrolü
    // BEKLENED: PASS
    [Test]
    public void GB02_AddSameProductMultipleTimes_InternalStateIsCorrect()
    {
        var cart = new Cart();
        var p1 = new Product(1, "P1", 50m, 10);

        cart.AddProduct(p1, 2);
        cart.AddProduct(p1, 3);

        var products = cart.GetProducts();
        Assert.That(products.Count, Is.EqualTo(1));
        Assert.That(products[p1], Is.EqualTo(5));
        Assert.That(cart.GetTotalPrice(), Is.EqualTo(250m));
    }

    // GB-03 ─────────────────────────────────────────────────
    // Gray-Box: Discount – %10 indirim istendiğinde sonuç doğru mu?
    // KASITLI BUG (İndirim Bug'ı): %50 sabit indirim uygulanıyor
    // BVA: Sınır değer: rate=10 (düşük oran, %50'den uzak)
    // BEKLENED: FAIL ← Bug yakalıyor
    [Test]
    public void GB03_DiscountService_ApplyTenPercent_ShouldReturn90_BUG()
    {
        var ds = new DiscountService();

        decimal result = ds.ApplyDiscount(100m, 10m);

        // Doğru beklenti: 100 * (1 - 0.10) = 90
        // Bug sonucu: 100 * (1 - 0.50) = 50
        Assert.That(result, Is.EqualTo(90m));
    }

    // GB-04 ─────────────────────────────────────────────────
    // Gray-Box: Discount – %0 indirim → Fiyat değişmemeli
    // BVA: Sınır değer: rate=0 (en düşük geçerli oran)
    // KASITLI BUG: Yine %50 sabit uygular
    // BEKLENED: FAIL ← Bug yakalıyor
    [Test]
    public void GB04_DiscountService_ApplyZeroPercent_PriceShouldNotChange_BUG()
    {
        var ds = new DiscountService();

        decimal result = ds.ApplyDiscount(200m, 0m);

        // Doğru beklenti: 200 * (1 - 0/100) = 200
        // Bug sonucu: 200 * (1 - 50/100) = 100
        Assert.That(result, Is.EqualTo(200m));
    }
}

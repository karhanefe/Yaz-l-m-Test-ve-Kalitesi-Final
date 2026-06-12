using NUnit.Framework;
using ECommerceApp.Core;
using System;

namespace ECommerceApp.Tests.UnitTests;

/// <summary>
/// White-Box (Unit) Test: CartWhiteBoxTests
/// İç kod yapısına erişerek dal ve durum kapsamı sağlama.
/// Teknikler: Statement Coverage, Branch Coverage, BVA
/// Test #: WB-01..WB-03  |  3 Test  |  3 PASS + 0 FAIL
/// </summary>
[TestFixture]
public class CartWhiteBoxTests
{
    // WB-01 ─────────────────────────────────────────────────
    // Dal: Yeni ürün ekleme → dictionary'e Add çağrısı
    // BVA: quantity=2 (geçerli pozitif)
    // BEKLENED: PASS
    [Test]
    public void WB01_AddProduct_NewProduct_QuantityStoredCorrectly()
    {
        var cart = new Cart();
        var product = new Product(1, "Test", 100m, 10);

        cart.AddProduct(product, 2);

        Assert.That(cart.GetProducts()[product], Is.EqualTo(2));
    }

    // WB-02 ─────────────────────────────────────────────────
    // Dal: Aynı ürün iki kez ekleme → değer güncelleme dalı
    // BVA: quantity=2+3=5 (toplam birikim)
    // BEKLENED: PASS
    [Test]
    public void WB02_AddProduct_SameProductTwice_AccumulatesQuantity()
    {
        var cart = new Cart();
        var product = new Product(1, "Test", 100m, 10);
        cart.AddProduct(product, 2);

        cart.AddProduct(product, 3);

        Assert.That(cart.GetProducts()[product], Is.EqualTo(5));
    }

    // WB-03 ─────────────────────────────────────────────────
    // Dal: Boş sepet → GetTotalPrice erken dönüş dalı
    // BVA: 0 ürün (sınır değer)
    // BEKLENED: PASS
    [Test]
    public void WB03_GetTotalPrice_EmptyCart_ReturnsZero()
    {
        var cart = new Cart();

        Assert.That(cart.GetTotalPrice(), Is.EqualTo(0m));
    }
}

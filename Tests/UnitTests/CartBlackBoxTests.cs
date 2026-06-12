using NUnit.Framework;
using ECommerceApp.Core;
using System;

namespace ECommerceApp.Tests.UnitTests;

/// <summary>
/// Black-Box Test: CartBlackBoxTests
/// Kullanıcı bakış açısından, iç yapıya bakmadan girdi/çıktı doğrulama.
/// Teknikler: Equivalence Partitioning (EP), Boundary Value Analysis (BVA)
/// Test #: BB-01..BB-04  |  4 Test  |  3 PASS + 1 FAIL
/// </summary>
[TestFixture]
public class CartBlackBoxTests
{
    // BB-01 ─────────────────────────────────────────────────
    // EP: Geçerli girdi – Çoklu ürün toplam fiyat hesabı
    // BVA: İki ayrı ürün, farklı miktar
    // BEKLENED: PASS
    [Test]
    public void BB01_GetTotalPrice_MultipleValidProducts_CalculatesCorrectly()
    {
        var cart = new Cart();
        var p1 = new Product(1, "P1", 100m, 10);
        var p2 = new Product(2, "P2", 200m, 10);
        cart.AddProduct(p1, 2); // 200
        cart.AddProduct(p2, 1); // 200

        Assert.That(cart.GetTotalPrice(), Is.EqualTo(400m));
    }

    // BB-02 ─────────────────────────────────────────────────
    // EP: Geçersiz girdi – Boş isimli ürün oluşturulmamalı
    // BEKLENED: PASS
    [Test]
    public void BB02_Product_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Product(1, "", 100m, 10));
    }

    // BB-03 ─────────────────────────────────────────────────
    // BVA: Stok tam sıfır (0) – Ürün sepete EKLENEMEMELİ
    // KASITLI BUG (Stok Bug'ı): `Stock < 0` kontrolü nedeniyle stok==0 olan ürün geçiyor
    // BEKLENED: FAIL ← Bug yakalıyor
    [Test]
    public void BB03_AddProduct_StockExactlyZero_ShouldThrowException_BUG()
    {
        var cart = new Cart();
        var p1 = new Product(1, "P1", 100m, 0); // Stok tam sıfır

        // Doğru davranış: InvalidOperationException fırlatmalı
        // Bug davranışı: Exception fırlatmıyor; ürün ekleniyor
        Assert.Throws<InvalidOperationException>(() => cart.AddProduct(p1, 1));
    }

    // BB-04 ─────────────────────────────────────────────────
    // EP: Sepette bulunmayan ürünü kaldırma → Exception fırlatılmamalı
    // BEKLENED: PASS
    [Test]
    public void BB04_RemoveProduct_ProductNotInCart_DoesNotThrow()
    {
        var cart = new Cart();
        var p1 = new Product(1, "P1", 100m, 10);

        Assert.DoesNotThrow(() => cart.RemoveProduct(p1, 1));
    }
}

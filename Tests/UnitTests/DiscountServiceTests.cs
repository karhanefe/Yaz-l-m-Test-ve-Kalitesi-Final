using NUnit.Framework;
using ECommerceApp.Core;
using System;

namespace ECommerceApp.Tests.UnitTests;

/// <summary>
/// White-Box Test: DiscountServiceTests
/// DiscountService iç mantığını dal kapsamıyla test eder.
/// Teknikler: BVA (0, 50, 100 oranları), EP (geçerli/geçersiz aralıklar)
/// Test #: DS-01..DS-03  |  3 Test  |  2 PASS + 1 FAIL
/// </summary>
[TestFixture]
public class DiscountServiceTests
{
    // DS-01 ─────────────────────────────────────────────────
    // BVA: Rate = 100 → Fiyat sıfır olmalı
    // KASITLI BUG (İndirim Bug'ı): %50 sabit indirim uygulanıyor
    // Hesap: 100 * (1 - 50/100) = 50  →  Beklenti: 0
    // BEKLENED: FAIL ← Bug yakalıyor
    [Test]
    public void DS01_ApplyDiscount_HundredPercentRate_ShouldReturnZero_BUG()
    {
        var ds = new DiscountService();

        decimal result = ds.ApplyDiscount(100m, 100m);

        // Doğru: 100 * (1 - 1.0) = 0
        // Bug: 100 * (1 - 0.5) = 50
        Assert.That(result, Is.EqualTo(0m));
    }

    // DS-02 ─────────────────────────────────────────────────
    // EP: Negatif oran → ArgumentException
    // BVA: rate = -1 (sınır altı)
    // BEKLENED: PASS
    [Test]
    public void DS02_ApplyDiscount_NegativeRate_ThrowsArgumentException()
    {
        var ds = new DiscountService();

        Assert.Throws<ArgumentException>(() => ds.ApplyDiscount(100m, -1m));
    }

    // DS-03 ─────────────────────────────────────────────────
    // EP: Negatif fiyat → ArgumentException
    // BVA: price = -0.01 (sınır altı)
    // BEKLENED: PASS
    [Test]
    public void DS03_ApplyDiscount_NegativePrice_ThrowsArgumentException()
    {
        var ds = new DiscountService();

        Assert.Throws<ArgumentException>(() => ds.ApplyDiscount(-0.01m, 10m));
    }
}

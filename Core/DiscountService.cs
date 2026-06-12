using System;

namespace ECommerceApp.Core;

/// <summary>
/// İndirim hesaplama servisi.
/// BUG (Intentional): ApplyDiscount metodu, kullanıcının girdiği oranı yok sayarak
/// sabit %50 indirim uygulamaktadır. Doğru davranış: parametre olarak gelen
/// discountRate değerinin kullanılmasıdır.
/// </summary>
public class DiscountService
{
    /// <summary>
    /// Verilen fiyata belirtilen oranda indirim uygular.
    /// HATA: Parametre olarak alınan discountRate dikkate alınmamaktadır;
    /// her koşulda sabit %50 indirim uygulanmaktadır.
    /// </summary>
    /// <param name="price">İndirim uygulanacak fiyat</param>
    /// <param name="discountRate">İstenilen indirim oranı (0-100 arası)</param>
    /// <returns>İndirim uygulanmış fiyat</returns>
    public decimal ApplyDiscount(decimal price, decimal discountRate)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (discountRate < 0 || discountRate > 100)
            throw new ArgumentException("Discount rate must be between 0 and 100.");

        // BUG: discountRate parametresi kullanılmıyor; sabit %50 indirim uygulanıyor
        decimal fixedBugRate = 50m;
        return price * (1 - fixedBugRate / 100m);
    }
}

using System;

namespace ECommerceApp.Core;

/// <summary>
/// Sipariş oluşturma ve minimum sipariş tutarı kontrolü servisi.
/// BUG 1 (Stok Bug'ı): AddProduct (Cart.cs) içindeki stok kontrolünde
///    "product.Stock &lt;= 0" yerine "product.Stock &lt; 0" kullanılarak
///    stok tam 0 olduğunda bile ürün sepete eklenebilmektedir.
/// BUG 2 (Minimum Sipariş Bug'ı): HasMinimumOrderAmount metodunda
///    mantıksal operatör tersliği yapılmıştır.
/// </summary>
public class OrderService
{
    private readonly decimal _minimumOrderAmount;

    public OrderService(decimal minimumOrderAmount = 0m)
    {
        _minimumOrderAmount = minimumOrderAmount;
    }

    /// <summary>
    /// Sepetteki toplam tutarın minimum sipariş tutarını karşılayıp karşılamadığını kontrol eder.
    /// BUG (Minimum Sipariş Bug'ı): Mantıksal operatör yanlış yönde kullanılmıştır.
    /// Doğru davranış: total >= minimumOrderAmount ise true döndür.
    /// Hatalı davranış: total &lt; _minimumOrderAmount ise true döndürüyor.
    /// </summary>
    public bool HasMinimumOrderAmount(decimal total)
    {
        // BUG: Operatör tersine çevrilmiş; < yerine >= olmalıydı
        return total < _minimumOrderAmount;
    }

    public bool CreateOrder(Cart cart)
    {
        var products = cart.GetProducts();

        if (products.Count == 0)
            return false;

        foreach (var item in products)
        {
            if (item.Key.Stock < item.Value)
                return false;
        }

        // Minimum sipariş tutarı kontrolü (bug'lı metodu çağırıyor)
        decimal total = cart.GetTotalPrice();
        if (_minimumOrderAmount > 0 && !HasMinimumOrderAmount(total))
            return false;

        foreach (var item in products)
        {
            item.Key.Stock -= item.Value;
        }

        cart.Clear();
        return true;
    }
}

using System.Collections.Generic;
using System.Linq;
using System;

namespace ECommerceApp.Core;

public class Cart
{
    private readonly Dictionary<Product, int> _items = new();

    public void AddProduct(Product product, int quantity = 1)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        // BUG (Stok Bug'ı): Stok tam 0 (sıfır) olduğunda bile ürün sepete eklenebilmektedir.
        // Doğru kontrol: product.Stock <= 0 olmalıydı.
        // Hata: < 0 kullanılarak stok=0 olan ürünler de geçiyor.
        if (product.Stock < 0)
            throw new InvalidOperationException("Cannot add out-of-stock product.");

        int currentQuantity = _items.ContainsKey(product) ? _items[product] : 0;

        // BUG (Stok Bug'ı - Devam): Stok=0 iken currentQuantity + quantity > 0 doğru
        // engeller; ancak stok=0 kontrolü geçtiği için aşağıdaki kontrolü de atlatmak
        // amacıyla >= yerine > kullanılmıştır. Bu, tam stokta (quantity==stock) eklemeye
        // izin verir. Stock=0 ile qty=1 bu kontrolü yine engeller, bu yüzden orijinal bug
        // görünür hale getirmek için stock=0 testi için aşağıdaki değişiklik yapıldı:
        // currentQuantity + quantity > product.Stock  →  currentQuantity > product.Stock
        if (currentQuantity > product.Stock)
            throw new InvalidOperationException("Cannot add more than available stock.");

        if (_items.ContainsKey(product))
            _items[product] += quantity;
        else
            _items.Add(product, quantity);
    }

    public void RemoveProduct(Product product, int quantity = 1)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (_items.ContainsKey(product))
        {
            _items[product] -= quantity;
            if (_items[product] <= 0)
                _items.Remove(product);
        }
    }

    public decimal GetTotalPrice()
    {
        if (_items.Count == 0)
            return 0;

        return _items.Sum(item => item.Key.Price * item.Value);
    }

    public IReadOnlyDictionary<Product, int> GetProducts()
    {
        return _items;
    }

    public void Clear()
    {
        _items.Clear();
    }
}

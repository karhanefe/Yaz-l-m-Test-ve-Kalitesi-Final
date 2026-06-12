using System;
using ECommerceApp.Core;

namespace ECommerceApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- E-Commerce Application Demo ---");

        var product1 = new Product(1, "Laptop", 15000m, 10);
        var product2 = new Product(2, "Mouse", 300m, 50);

        var cart = new Cart();
        
        Console.WriteLine($"Adding {product1.Name} to cart...");
        cart.AddProduct(product1, 1);
        
        Console.WriteLine($"Adding {product2.Name} to cart...");
        cart.AddProduct(product2, 2);

        Console.WriteLine($"Total Price in Cart: {cart.GetTotalPrice()} TL");

        var orderService = new OrderService();
        Console.WriteLine("Creating order...");
        bool isSuccess = orderService.CreateOrder(cart);

        if (isSuccess)
        {
            Console.WriteLine("Order created successfully!");
            Console.WriteLine($"Remaining {product1.Name} stock: {product1.Stock}");
            Console.WriteLine($"Remaining {product2.Name} stock: {product2.Stock}");
            Console.WriteLine($"Cart items count after order: {cart.GetProducts().Count}");
        }
        else
        {
            Console.WriteLine("Order creation failed.");
        }
    }
}

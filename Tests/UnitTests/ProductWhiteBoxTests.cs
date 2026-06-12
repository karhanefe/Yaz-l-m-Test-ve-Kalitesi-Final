using NUnit.Framework;
using ECommerceApp.Core;
using System;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class ProductWhiteBoxTests
{
    [Test]
    public void Constructor_NegativePrice_ThrowsArgumentException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(1, "Test", -10m, 5));
    }

    [Test]
    public void Constructor_NegativeStock_ThrowsArgumentException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() => new Product(1, "Test", 10m, -5));
    }
}

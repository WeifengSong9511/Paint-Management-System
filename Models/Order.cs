using System;

namespace MyConsoleApp.Models;

public class Order
{
    public readonly DateTime CreateAt;
    public PaintProduct Product {get; set;}
    public int Quantity {get; set;}
    public decimal TotalPrice {get; set;}
    public Order(PaintProduct product, int quantity)
    {
        Product = product;
        Quantity = quantity;
        CreateAt = DateTime.Now;
        TotalPrice = product.GetFinalPrice() * quantity;
    }
    public void DisplayOrder()
    {
        Console.WriteLine($"Create At: {CreateAt}");
        Console.WriteLine($"Name: {Product.Name}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"TotalPrice: {TotalPrice:F2}");
    }
    public void GetTotalPrice()
    {
        Console.WriteLine($"Total Price: {TotalPrice:F2}");
    }
}

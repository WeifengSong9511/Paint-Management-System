using System;
using System.Dynamic;
using MyConsoleApp.Enum;
using MyConsoleApp.Interface;
namespace MyConsoleApp.Models;

public class PaintProduct : IBuyable
{
    public readonly decimal TaxRate;
    public const decimal DefaultDiscount = 0.05m;
    public string Name{get; set;}
    public PaintType Type{get; set;}
    public PaintSpecification Specification{get; set;}
    public decimal Price{get; set;}
    public PaintProduct(string name, PaintType type, PaintSpecification specification, decimal price)
    {
        Name = name;
        Type = type;
        Specification = specification;
        Price = price;
        TaxRate = 0.10m;
    }
    public decimal GetFinalPrice()
    {
        decimal discountPrice = Price * (1- DefaultDiscount);
        decimal finalPrice = discountPrice * (1 + TaxRate);
        return Math.Round(finalPrice,2);
    }
    public decimal GetMaxDiscount(int rate, bool isOverridable)
    {
        if (isOverridable)
        {
            return rate/100m;
        }
        else
        {
            return DefaultDiscount;
        }
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Type: {Type}");
        Specification.DisplaySpecification();
        Console.WriteLine($"original price: {Price:F2}");
        Console.WriteLine($"Final Price: {GetFinalPrice():F2}");
    }
}

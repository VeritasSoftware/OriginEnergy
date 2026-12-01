using OriginEnergy.BusinessLogic.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OriginEnergy.BusinessLogic.Services;

public class OrderService : IOrderService
{
    private readonly List<OrderItem> _items = new();
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public void AddItem<TProduct>(TProduct product, decimal quantityOrWeight)
        where TProduct : BaseProduct
    {
        _items.Add(new OrderItem(product, quantityOrWeight));
    }

    public decimal CalculateTotal()
    {
        return Math.Round(_items.Sum(item => item.GetTotalCost()), 2, MidpointRounding.AwayFromZero);
    }

    public void PrintReceipt()
    {
        Console.WriteLine("--- Product Shop Order Receipt ---");
        foreach (var item in _items)
        {
            Console.WriteLine($"{item.Product.Name} (x{item.QuantityOrWeight}): {item.GetTotalCost():C}");
        }
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Total Cost: {CalculateTotal():C}");
    }
}
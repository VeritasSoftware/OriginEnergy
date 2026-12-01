using OriginEnergy.BusinessLogic.Models;
using System.Collections.Generic;

namespace OriginEnergy.BusinessLogic.Services
{
    public interface IOrderService
    {
        IReadOnlyList<OrderItem> Items { get; }

        void AddItem<TProduct>(TProduct product, decimal quantityOrWeight) where TProduct : BaseProduct;
        decimal CalculateTotal();
        void PrintReceipt();
    }
}